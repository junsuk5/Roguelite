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
            _renderer = GetComponent<SpriteRenderer>();
            if (_renderer == null)
            {
                _renderer = gameObject.AddComponent<SpriteRenderer>();
            }

            _renderer.sprite = PixelSpriteFactory.GetPlayerSprite();
            _renderer.material = PixelSpriteFactory.UnlitSpriteMaterial;
            _renderer.sortingOrder = 20;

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

            PixelCameraController.Instance?.AddShake(0.08f);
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
            var ghost = new GameObject("DashAfterimage");
            ghost.transform.position = transform.position;

            SpriteRenderer sr = ghost.AddComponent<SpriteRenderer>();
            sr.sprite = _renderer != null ? _renderer.sprite : PixelSpriteFactory.GetPlayerSprite();
            sr.material = PixelSpriteFactory.UnlitSpriteMaterial;
            sr.flipX = _renderer != null && _renderer.flipX;
            sr.sortingOrder = 18;
            sr.color = new Color(0.30f, 0.90f, 1.00f, 0.65f);

            ghost.AddComponent<AfterimageFade>();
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
            int damage = boosted ? Mathf.RoundToInt(_stats.FinisherDamage * 1.45f) : _stats.FinisherDamage;
            float slashRadius = boosted ? _stats.FinisherSlashRadius * 1.25f : _stats.FinisherSlashRadius;
            int fanCount = boosted ? Mathf.Max(3, _stats.ProjectileCount + 2) : Mathf.Max(3, _stats.ProjectileCount + 1);

            SlashEffect.Spawn(transform.position + (Vector3)(dir * 0.4f), dir, slashRadius, damage, 10.5f);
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

            PixelCameraController.Instance?.AddShake(0.28f);
            GameManager.Instance.DamagePlayer(amount);
        }

        private void UpdateSpriteState()
        {
            if (_renderer == null)
            {
                return;
            }

            if (Mathf.Abs(_moveInput.x) > 0.05f)
            {
                _renderer.flipX = _moveInput.x < 0f;
            }

            if (_hitFlashTimer > 0f)
            {
                _renderer.color = new Color(1f, 0.25f, 0.25f, 1f);
            }
            else if (_dashBoostTimer > 0f)
            {
                float glow = 0.7f + Mathf.PingPong(Time.time * 10f, 0.3f);
                _renderer.color = new Color(1f, 0.92f * glow + 0.2f, 0.55f, 1f);
            }
            else if (_invulnTimer > 0f)
            {
                _renderer.color = new Color(0.75f, 0.95f, 1f, 0.65f);
            }
            else
            {
                _renderer.color = Color.white;
            }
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

        private sealed class AfterimageFade : MonoBehaviour
        {
            private SpriteRenderer _sr;
            private float _elapsed;
            private const float Duration = 0.22f;

            private void Awake()
            {
                _sr = GetComponent<SpriteRenderer>();
            }

            private void Update()
            {
                _elapsed += Time.deltaTime;
                float t = _elapsed / Duration;
                if (t >= 1f)
                {
                    Destroy(gameObject);
                    return;
                }

                if (_sr != null)
                {
                    Color c = _sr.color;
                    c.a = Mathf.Lerp(0.65f, 0f, t);
                    _sr.color = c;
                }
            }
        }
    }
}
