using System.Collections.Generic;
using UnityEngine;

namespace Roguelite.Prototype
{
    public enum EnemyKind
    {
        Chaser,
        Charger
    }

    public sealed class EnemyController : MonoBehaviour
    {
        public static readonly List<EnemyController> ActiveEnemies = new List<EnemyController>();

        private EnemyKind _kind;
        private int _maxHp;
        private int _currentHp;
        private float _moveSpeed;
        private int _contactDamage;
        private int _expValue;
        private float _hitRadius = 0.45f;

        private SpriteRenderer _renderer;
        private Color _baseColor = Color.white;
        private float _flashTimer;
        private Vector2 _knockbackVelocity;

        // Charger state machine
        private enum ChargerState { Approach, Telegraph, Dash, Recover }
        private ChargerState _chargerState = ChargerState.Approach;
        private float _stateTimer;
        private Vector2 _chargeDir;

        public float HitRadius => _hitRadius;

        public static EnemyController Spawn(EnemyKind kind, Vector3 position, float difficultyScale)
        {
            var go = new GameObject(kind == EnemyKind.Chaser ? "Enemy_Chaser" : "Enemy_Charger");
            go.transform.position = position;

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = kind == EnemyKind.Chaser
                ? PixelSpriteFactory.GetChaserSprite()
                : PixelSpriteFactory.GetChargerSprite();
            sr.material = PixelSpriteFactory.UnlitSpriteMaterial;
            sr.sortingOrder = 10;

            var enemy = go.AddComponent<EnemyController>();
            enemy._renderer = sr;
            enemy.Initialize(kind, difficultyScale);
            return enemy;
        }

        private void OnEnable()
        {
            if (!ActiveEnemies.Contains(this))
            {
                ActiveEnemies.Add(this);
            }
        }

        private void OnDisable()
        {
            ActiveEnemies.Remove(this);
        }

        private void Initialize(EnemyKind kind, float difficultyScale)
        {
            _kind = kind;
            if (kind == EnemyKind.Chaser)
            {
                _maxHp = Mathf.RoundToInt(24f * difficultyScale);
                _moveSpeed = 2.55f + Mathf.Min(1.2f, (difficultyScale - 1f) * 0.45f);
                _contactDamage = 10;
                _expValue = 12;
                _hitRadius = 0.46f;
            }
            else
            {
                _maxHp = Mathf.RoundToInt(34f * difficultyScale);
                _moveSpeed = 2.95f + Mathf.Min(1.3f, (difficultyScale - 1f) * 0.5f);
                _contactDamage = 15;
                _expValue = 22;
                _hitRadius = 0.48f;
            }

            _currentHp = _maxHp;
            _baseColor = Color.white;
        }

        public void TakeDamage(int amount, Vector2 knockbackImpulse, bool isCritical)
        {
            if (_currentHp <= 0)
            {
                return;
            }

            _currentHp -= amount;
            _knockbackVelocity += knockbackImpulse;
            _flashTimer = 0.10f;

            if (_renderer != null)
            {
                _renderer.color = new Color(3f, 3f, 3f, 1f);
            }

            DamagePopup.Spawn(transform.position, amount, isCritical);

            if (isCritical)
            {
                GameManager.Instance?.TriggerHitstop(0.03f);
            }

            if (_currentHp <= 0)
            {
                Die();
            }
        }

        private void Die()
        {
            ExpGem.Spawn(transform.position, _expValue);
            GameManager.Instance?.NotifyEnemyKilled();
            Destroy(gameObject);
        }

        private void Update()
        {
            if (GameManager.Instance == null || GameManager.Instance.IsGameOver)
            {
                return;
            }

            PlayerController player = PlayerController.Instance;
            if (player == null)
            {
                return;
            }

            UpdateVisualFlash();

            Vector2 toPlayer = player.transform.position - transform.position;
            float dist = toPlayer.magnitude;
            Vector2 dirToPlayer = dist > 0.001f ? toPlayer / dist : Vector2.right;

            Vector2 moveVel = _kind == EnemyKind.Chaser
                ? dirToPlayer * _moveSpeed
                : ComputeChargerVelocity(dirToPlayer, dist);

            Vector2 separation = ComputeSeparation();

            Vector2 totalVel = moveVel + separation + _knockbackVelocity;
            transform.position += (Vector3)(totalVel * Time.deltaTime);

            _knockbackVelocity = Vector2.Lerp(_knockbackVelocity, Vector2.zero, 1f - Mathf.Exp(-14f * Time.deltaTime));

            if (_renderer != null && Mathf.Abs(totalVel.x) > 0.1f)
            {
                _renderer.flipX = totalVel.x < 0f;
            }

            float contactDist = _hitRadius + player.HitRadius;
            if (dist <= contactDist)
            {
                player.TryTakeDamage(_contactDamage, dirToPlayer);
            }
        }

        private Vector2 ComputeChargerVelocity(Vector2 dirToPlayer, float distToPlayer)
        {
            switch (_chargerState)
            {
                case ChargerState.Approach:
                    if (distToPlayer <= 5.2f)
                    {
                        _chargerState = ChargerState.Telegraph;
                        _stateTimer = 0.45f;
                        _chargeDir = dirToPlayer;
                    }
                    return dirToPlayer * _moveSpeed;

                case ChargerState.Telegraph:
                    _stateTimer -= Time.deltaTime;
                    if (_renderer != null && _flashTimer <= 0f)
                    {
                        float blink = Mathf.PingPong(Time.time * 24f, 1f);
                        _renderer.color = Color.Lerp(_baseColor, new Color(1f, 0.25f, 0.25f, 1f), blink);
                    }

                    if (_stateTimer <= 0f)
                    {
                        _chargerState = ChargerState.Dash;
                        _stateTimer = 0.38f;
                        if (_renderer != null && _flashTimer <= 0f)
                        {
                            _renderer.color = new Color(1f, 0.5f, 0.2f, 1f);
                        }
                    }
                    return Vector2.zero;

                case ChargerState.Dash:
                    _stateTimer -= Time.deltaTime;
                    if (_stateTimer <= 0f)
                    {
                        _chargerState = ChargerState.Recover;
                        _stateTimer = 0.65f;
                        if (_renderer != null && _flashTimer <= 0f)
                        {
                            _renderer.color = _baseColor;
                        }
                    }
                    return _chargeDir * (_moveSpeed * 3.4f);

                case ChargerState.Recover:
                default:
                    _stateTimer -= Time.deltaTime;
                    if (_stateTimer <= 0f)
                    {
                        _chargerState = ChargerState.Approach;
                    }
                    return dirToPlayer * (_moveSpeed * 0.35f);
            }
        }

        private Vector2 ComputeSeparation()
        {
            Vector2 push = Vector2.zero;
            const float minDist = 0.85f;
            float minDistSqr = minDist * minDist;

            for (int i = 0; i < ActiveEnemies.Count; i++)
            {
                EnemyController other = ActiveEnemies[i];
                if (other == null || other == this)
                {
                    continue;
                }

                Vector2 diff = transform.position - other.transform.position;
                float sqr = diff.sqrMagnitude;
                if (sqr > 0.0001f && sqr < minDistSqr)
                {
                    float d = Mathf.Sqrt(sqr);
                    push += (diff / d) * ((minDist - d) * 3.5f);
                }
            }

            return Vector2.ClampMagnitude(push, 4f);
        }

        private void UpdateVisualFlash()
        {
            if (_flashTimer <= 0f)
            {
                return;
            }

            _flashTimer -= Time.deltaTime;
            if (_flashTimer <= 0f && _renderer != null)
            {
                _renderer.color = _baseColor;
            }
        }
    }
}
