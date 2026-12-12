using Roguelite.Prototype.Common;
using Roguelite.Prototype.Domain;
using UnityEngine;

namespace Roguelite.Prototype
{
    public sealed class PlayerController : MonoBehaviour
    {
        public static PlayerController Instance { get; private set; }

        private readonly PlayerStats _stats = new PlayerStats();
        private IPlayerInput _input = new InputSystemPlayerInput();

        private SpriteRenderer _renderer;
        private PlayerAnimatorView _animatorView;
        private Transform _visualTransform;
        private Transform _weaponPivot;
        private Transform _muzzlePoint;
        private Transform _shadowTransform;
        private Rigidbody2D _rb;
        private Vector2 _moveInput;
        private Vector2 _lastAimDir = Vector2.right;

        private bool _isDashing;
        private Vector2 _dashDir;
        private float _dashTimer;
        private float _dashCooldownTimer;
        private float _invulnTimer;
        private float _afterimageTimer;
        private float _dashBoostTimer;

        private float _autoFireTimer;
        private float _finisherCooldownTimer;
        private float _hitFlashTimer;

        public PlayerStats Stats => _stats;
        public PlayerAnimatorView AnimatorView => _animatorView;
        public Transform VisualTransform => _visualTransform;
        public Transform WeaponPivot => _weaponPivot;
        public Transform MuzzlePoint => _muzzlePoint;
        public Transform ShadowTransform => _shadowTransform;
        public float HitRadius => 0.42f;
        public bool IsDashing => _isDashing;
        public bool IsInvulnerable => _invulnTimer > 0f;
        public bool IsDashBoostReady => _dashBoostTimer > 0f;
        public float DashCooldownNormalized => _stats.DashCooldown > 0f ? Mathf.Clamp01(1f - _dashCooldownTimer / _stats.DashCooldown) : 1f;
        public float FinisherCooldownNormalized => _stats.FinisherCooldown > 0f ? Mathf.Clamp01(1f - _finisherCooldownTimer / _stats.FinisherCooldown) : 1f;

        public void SetInputSource(IPlayerInput inputSource)
        {
            _input = inputSource ?? new InputSystemPlayerInput();
        }

        public void InitializeComponents()
        {
            EnsureCompositeChildren();

            _rb = GetComponent<Rigidbody2D>();
            if (_rb == null)
            {
                _rb = gameObject.AddComponent<Rigidbody2D>();
            }

            _rb.bodyType = RigidbodyType2D.Kinematic;
            _rb.gravityScale = 0f;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            _rb.freezeRotation = true;
        }

        private void EnsureCompositeChildren()
        {
            _visualTransform = transform.Find("Visual");
            if (_visualTransform == null)
            {
                var visualGo = new GameObject("Visual");
                _visualTransform = visualGo.transform;
                _visualTransform.SetParent(transform, false);
                _visualTransform.localPosition = Vector3.zero;
            }

            _renderer = _visualTransform.GetComponent<SpriteRenderer>();
            if (_renderer == null)
            {
                _renderer = _visualTransform.gameObject.AddComponent<SpriteRenderer>();
            }

            _renderer.sprite = PixelSpriteFactory.GetPlayerSprite();
            _renderer.material = PixelSpriteFactory.UnlitSpriteMaterial;
            _renderer.sortingOrder = 20;

            _animatorView = _visualTransform.GetComponent<PlayerAnimatorView>();
            if (_animatorView == null)
            {
                _animatorView = _visualTransform.gameObject.AddComponent<PlayerAnimatorView>();
            }

            _animatorView.Initialize(_renderer);

            _shadowTransform = transform.Find("Shadow");
            if (_shadowTransform == null)
            {
                var shadowGo = new GameObject("Shadow");
                _shadowTransform = shadowGo.transform;
                _shadowTransform.SetParent(transform, false);
                _shadowTransform.localPosition = new Vector3(0f, -0.72f, 0f);
                _shadowTransform.localScale = new Vector3(1.25f, 1.1f, 1f);

                SpriteRenderer shadowSr = shadowGo.AddComponent<SpriteRenderer>();
                shadowSr.sprite = PixelSpriteFactory.GetShadowSprite();
                shadowSr.material = PixelSpriteFactory.UnlitSpriteMaterial;
                shadowSr.sortingOrder = 19;
            }

            _weaponPivot = transform.Find("WeaponPivot");
            if (_weaponPivot == null)
            {
                var pivotGo = new GameObject("WeaponPivot");
                _weaponPivot = pivotGo.transform;
                _weaponPivot.SetParent(transform, false);
                _weaponPivot.localPosition = Vector3.zero;
            }

            _muzzlePoint = _weaponPivot.Find("MuzzlePoint");
            if (_muzzlePoint == null)
            {
                var muzzleGo = new GameObject("MuzzlePoint");
                _muzzlePoint = muzzleGo.transform;
                _muzzlePoint.SetParent(_weaponPivot, false);
                _muzzlePoint.localPosition = new Vector3(0.4f, 0f, 0f);
            }
        }

        private void Awake()
        {
            Instance = this;
            InitializeComponents();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Update()
        {
            if (GameManager.Instance == null || GameManager.Instance.IsGameOver || GameManager.Instance.IsLevelUpPaused)
            {
                return;
            }

            ReadInput();
            UpdateTimers();
            HandleDashVisuals();
            HandleAutoAttack();
            UpdateSpriteState();
        }

        private void FixedUpdate()
        {
            if (_rb == null)
            {
                return;
            }

            if (GameManager.Instance == null || GameManager.Instance.IsGameOver || GameManager.Instance.IsLevelUpPaused)
            {
                _rb.linearVelocity = Vector2.zero;
                return;
            }

            Vector2 velocity = _isDashing ? _dashDir * _stats.DashSpeed : _moveInput * _stats.MoveSpeed;
            _rb.linearVelocity = velocity;
        }

        private void ReadInput()
        {
            Vector2 move = _input.Move;
            if (move.sqrMagnitude > 0.01f)
            {
                move.Normalize();
                _lastAimDir = move;
            }

            if (_input.DashPressed && _dashCooldownTimer <= 0f && !_isDashing)
            {
                StartDash(move.sqrMagnitude > 0.01f ? move : _lastAimDir);
            }

            if (_input.KeyboardFinisherPressed)
            {
                TryTriggerStylishFinisher(false);
            }

            _moveInput = move;

            if (_input.MouseFinisherPressed)
            {
                TryTriggerStylishFinisher(true);
            }
        }

        private void StartDash(Vector2 direction)
        {
            _isDashing = true;
            _dashDir = direction.normalized;
            _dashTimer = _stats.DashDuration;
            _dashCooldownTimer = _stats.DashCooldown;
            _invulnTimer = Mathf.Max(_invulnTimer, _stats.DashInvulnDuration);
            _dashBoostTimer = _stats.DashBoostWindow;
            _afterimageTimer = 0f;

            GameEventBus.Publish(new CameraShakeRequestedEvent(0.08f));
        }

        private void UpdateTimers()
        {
            float dt = Time.deltaTime;

            if (_isDashing)
            {
                _dashTimer -= dt;
                if (_dashTimer <= 0f)
                {
                    _isDashing = false;
                }
            }

            if (_dashCooldownTimer > 0f) _dashCooldownTimer -= dt;
            if (_invulnTimer > 0f) _invulnTimer -= dt;
            if (_dashBoostTimer > 0f) _dashBoostTimer -= dt;
            if (_finisherCooldownTimer > 0f) _finisherCooldownTimer -= dt;
            if (_hitFlashTimer > 0f) _hitFlashTimer -= dt;
        }

        private void HandleDashVisuals()
        {
            if (!_isDashing)
            {
                return;
            }

            _afterimageTimer -= Time.deltaTime;
            if (_afterimageTimer <= 0f)
            {
                _afterimageTimer = 0.03f;
                SpawnAfterimage();
            }
        }

        private void SpawnAfterimage()
        {
            Sprite sprite = _renderer != null ? _renderer.sprite : PixelSpriteFactory.GetPlayerSprite();
            bool flipX = _renderer != null && _renderer.flipX;
            PlayerAfterimage.Spawn(transform.position, sprite, flipX);
        }

        private void HandleAutoAttack()
        {
            _autoFireTimer -= Time.deltaTime;
            if (_autoFireTimer > 0f)
            {
                return;
            }

            EnemyController target = FindNearestEnemy(_stats.AutoRange);
            if (target == null)
            {
                return;
            }

            _autoFireTimer = _stats.AutoFireInterval;
            Vector2 baseDir = ((Vector2)(target.transform.position - transform.position)).normalized;
            FireSpread(baseDir, _stats.ProjectileCount, 12f, _stats.ProjectileSpeed, _stats.AutoDamage, 3.8f, false, 0);
        }

        public void TryTriggerStylishFinisher(bool aimAtMouse)
        {
            bool boosted = _dashBoostTimer > 0f;
            if (!boosted && _finisherCooldownTimer > 0f)
            {
                return;
            }

            Vector2 dir = ResolveFinisherDirection(aimAtMouse);
            OrientWeaponPivot(dir);
            _animatorView?.TriggerAttack(boosted ? 0.28f : 0.22f, dir.x);
            int damage = boosted ? Mathf.RoundToInt(_stats.FinisherDamage * 1.45f) : _stats.FinisherDamage;
            float slashRadius = boosted ? _stats.FinisherSlashRadius * 1.25f : _stats.FinisherSlashRadius;
            int fanCount = boosted ? Mathf.Max(3, _stats.ProjectileCount + 2) : Mathf.Max(3, _stats.ProjectileCount + 1);

            Vector3 spawnOrigin = _muzzlePoint != null ? _muzzlePoint.position : transform.position + (Vector3)(dir * 0.4f);
            SlashEffect.Spawn(spawnOrigin, dir, slashRadius, damage, 10.5f);
            FireSpread(dir, fanCount, 16f, _stats.ProjectileSpeed * 1.25f, Mathf.RoundToInt(damage * 0.65f), 6.5f, true, boosted ? 2 : 1);

            if (boosted)
            {
                _dashBoostTimer = 0f;
                _finisherCooldownTimer = Mathf.Min(_finisherCooldownTimer, _stats.FinisherCooldown * 0.45f);
            }
            else
            {
                _finisherCooldownTimer = _stats.FinisherCooldown;
            }
        }

        private Vector2 ResolveFinisherDirection(bool aimAtMouse)
        {
            if (aimAtMouse && _input.TryGetMouseAimWorldPosition(Camera.main, out Vector3 worldPos))
            {
                Vector2 toMouse = (Vector2)(worldPos - transform.position);
                if (toMouse.sqrMagnitude > 0.04f)
                {
                    return toMouse.normalized;
                }
            }

            EnemyController nearest = FindNearestEnemy(_stats.AutoRange * 1.2f);
            if (nearest != null)
            {
                return ((Vector2)(nearest.transform.position - transform.position)).normalized;
            }

            return _lastAimDir.sqrMagnitude > 0.01f ? _lastAimDir.normalized : Vector2.right;
        }

        private void FireSpread(
            Vector2 baseDir,
            int count,
            float spreadDegrees,
            float speed,
            int damage,
            float knockback,
            bool isFinisher,
            int pierce)
        {
            int safeCount = Mathf.Max(1, count);
            float startAngle = -spreadDegrees * (safeCount - 1) * 0.5f;
            float baseAngle = Mathf.Atan2(baseDir.y, baseDir.x) * Mathf.Rad2Deg;

            for (int i = 0; i < safeCount; i++)
            {
                float angleRad = (baseAngle + startAngle + i * spreadDegrees) * Mathf.Deg2Rad;
                Vector2 dir = new Vector2(Mathf.Cos(angleRad), Mathf.Sin(angleRad));
                Projectile.Spawn(transform.position + (Vector3)(dir * 0.45f), dir, speed, damage, knockback, isFinisher, pierce);
            }
        }

        private EnemyController FindNearestEnemy(float maxRange)
        {
            EnemyController best = null;
            float bestDistSqr = maxRange * maxRange;
            var enemies = EnemyController.ActiveEnemies;

            for (int i = 0; i < enemies.Count; i++)
            {
                EnemyController enemy = enemies[i];
                if (enemy == null)
                {
                    continue;
                }

                float sqr = (enemy.transform.position - transform.position).sqrMagnitude;
                if (sqr < bestDistSqr)
                {
                    bestDistSqr = sqr;
                    best = enemy;
                }
            }

            return best;
        }

        public void TryTakeDamage(int amount, Vector2 hitDir)
        {
            if (IsInvulnerable || GameManager.Instance == null || GameManager.Instance.IsGameOver)
            {
                return;
            }

            _invulnTimer = 0.55f;
            _hitFlashTimer = 0.16f;
            transform.position += (Vector3)(hitDir.normalized * 0.25f);

            GameEventBus.Publish(new CameraShakeRequestedEvent(0.28f));
            GameManager.Instance.DamagePlayer(amount);
        }

        private void UpdateSpriteState()
        {
            OrientWeaponPivot(_lastAimDir);
            _animatorView?.Tick(
                _moveInput,
                _isDashing,
                _hitFlashTimer > 0f,
                _dashBoostTimer > 0f,
                _invulnTimer > 0f,
                Time.deltaTime);
        }

        private void OrientWeaponPivot(Vector2 aimDir)
        {
            if (_weaponPivot == null || aimDir.sqrMagnitude <= 0.0001f)
            {
                return;
            }

            float angle = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg;
            _weaponPivot.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        // Upgrade hooks
        public void UpgradeFireRate(float multiplier)
        {
            _stats.UpgradeFireRate(multiplier);
        }

        public void AddProjectileCount(int delta)
        {
            _stats.AddProjectileCount(delta);
        }

        public void UpgradeDashCooldown(float multiplier)
        {
            _stats.UpgradeDashCooldown(multiplier);
        }

        public void UpgradeFinisherPower(int bonusDamage, float bonusRadius)
        {
            _stats.UpgradeFinisherPower(bonusDamage, bonusRadius);
        }

        public void UpgradeMoveSpeed(float bonus)
        {
            _stats.UpgradeMoveSpeed(bonus);
        }
    }
}
