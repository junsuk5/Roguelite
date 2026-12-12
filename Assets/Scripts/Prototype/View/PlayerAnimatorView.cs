using UnityEngine;

namespace Roguelite.Prototype
{
    public enum PlayerAnimState
    {
        Idle,
        Walk,
        Dash,
        Attack
    }

    public sealed class PlayerAnimatorView : MonoBehaviour
    {
        private SpriteRenderer _renderer;
        private Sprite _idleSprite;
        private Sprite _walkSprite;
        private Sprite _dashSprite;
        private Sprite _attackSprite;

        private float _walkCycleTimer;
        private bool _walkStepToggle;
        private float _attackAnimTimer;
        private float _idleBreathTimer;

        public PlayerAnimState CurrentState { get; private set; } = PlayerAnimState.Idle;
        public Sprite CurrentSprite => _renderer != null ? _renderer.sprite : _idleSprite;
        public bool IsFlippedX => _renderer != null && _renderer.flipX;

        public void Initialize(SpriteRenderer renderer)
        {
            _renderer = renderer;
            _idleSprite = PixelSpriteFactory.GetPlayerSprite();
            _walkSprite = PixelSpriteFactory.GetPlayerWalkSprite();
            _dashSprite = PixelSpriteFactory.GetPlayerDashSprite();
            _attackSprite = PixelSpriteFactory.GetPlayerAttackSprite();

            if (_renderer != null)
            {
                _renderer.sprite = _idleSprite;
            }
        }

        public void TriggerAttack(float duration = 0.24f, float facingX = 0f)
        {
            _attackAnimTimer = Mathf.Max(_attackAnimTimer, duration);
            if (_renderer != null && Mathf.Abs(facingX) > 0.05f)
            {
                _renderer.flipX = facingX < 0f;
            }

            CurrentState = PlayerAnimState.Attack;
            if (_renderer != null)
            {
                _renderer.sprite = _attackSprite;
            }
        }

        public void Tick(
            Vector2 moveInput,
            bool isDashing,
            bool isHitFlashing,
            bool isDashBoostReady,
            bool isInvulnerable,
            float deltaTime)
        {
            if (_renderer == null)
            {
                return;
            }

            if (_attackAnimTimer > 0f)
            {
                _attackAnimTimer -= deltaTime;
            }

            if (Mathf.Abs(moveInput.x) > 0.05f && _attackAnimTimer <= 0f)
            {
                _renderer.flipX = moveInput.x < 0f;
            }

            bool isMoving = moveInput.sqrMagnitude > 0.01f;
            if (_attackAnimTimer > 0f)
            {
                CurrentState = PlayerAnimState.Attack;
            }
            else if (isDashing)
            {
                CurrentState = PlayerAnimState.Dash;
            }
            else if (isMoving)
            {
                CurrentState = PlayerAnimState.Walk;
            }
            else
            {
                CurrentState = PlayerAnimState.Idle;
            }

            UpdatePoseAndTransform(moveInput, deltaTime);
            UpdateTint(isHitFlashing, isDashBoostReady, isInvulnerable);
        }

        private void UpdatePoseAndTransform(Vector2 moveInput, float deltaTime)
        {
            Vector3 targetScale = Vector3.one;
            Vector3 targetLocalPos = Vector3.zero;
            float targetAngleZ = 0f;

            switch (CurrentState)
            {
                case PlayerAnimState.Attack:
                    _renderer.sprite = _attackSprite;
                    targetScale = new Vector3(1.12f, 1.06f, 1f);
                    float lungeDir = _renderer.flipX ? -1f : 1f;
                    targetLocalPos = new Vector3(lungeDir * 0.12f, 0.03f, 0f);
                    targetAngleZ = -lungeDir * 5f;
                    break;

                case PlayerAnimState.Dash:
                    _renderer.sprite = _dashSprite;
                    targetScale = new Vector3(1.18f, 0.86f, 1f);
                    float dashSign = _renderer.flipX ? -1f : 1f;
                    targetAngleZ = -dashSign * 7f;
                    break;

                case PlayerAnimState.Walk:
                    _walkCycleTimer += deltaTime;
                    if (_walkCycleTimer >= 0.11f)
                    {
                        _walkCycleTimer -= 0.11f;
                        _walkStepToggle = !_walkStepToggle;
                    }

                    _renderer.sprite = _walkStepToggle ? _walkSprite : _idleSprite;
                    float bounce = _walkStepToggle ? 0.07f : 0f;
                    targetLocalPos = new Vector3(0f, bounce, 0f);
                    float lean = Mathf.Abs(moveInput.x) > 0.05f ? -Mathf.Sign(moveInput.x) * 4f : 0f;
                    targetAngleZ = lean;
                    break;

                case PlayerAnimState.Idle:
                default:
                    _walkCycleTimer = 0f;
                    _walkStepToggle = false;
                    _idleBreathTimer += deltaTime;
                    _renderer.sprite = _idleSprite;
                    float breath = Mathf.Sin(_idleBreathTimer * 4.2f) * 0.025f;
                    targetScale = new Vector3(1f - breath * 0.5f, 1f + breath, 1f);
                    break;
            }

            float lerpT = 1f - Mathf.Exp(-20f * deltaTime);
            transform.localScale = Vector3.Lerp(transform.localScale, targetScale, lerpT);
            transform.localPosition = Vector3.Lerp(transform.localPosition, targetLocalPos, lerpT);
            Quaternion targetRot = Quaternion.Euler(0f, 0f, targetAngleZ);
            transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRot, lerpT);
        }

        private void UpdateTint(bool isHitFlashing, bool isDashBoostReady, bool isInvulnerable)
        {
            if (isHitFlashing)
            {
                _renderer.color = new Color(1f, 0.25f, 0.25f, 1f);
            }
            else if (isDashBoostReady)
            {
                float glow = 0.7f + Mathf.PingPong(Time.time * 10f, 0.3f);
                _renderer.color = new Color(1f, 0.92f * glow + 0.2f, 0.55f, 1f);
            }
            else if (isInvulnerable)
            {
                _renderer.color = new Color(0.75f, 0.95f, 1f, 0.65f);
            }
            else
            {
                _renderer.color = Color.white;
            }
        }
    }
}
