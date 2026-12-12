using Roguelite.Prototype.Common;
using Roguelite.Prototype.Domain;
using UnityEngine;

namespace Roguelite.Prototype
{
    public sealed class ExpGem : MonoBehaviour, IPoolable
    {
        private static readonly ComponentPool<ExpGem> Pool = new ComponentPool<ExpGem>(
            CreatePooledInstance,
            defaultCapacity: 32,
            maxSize: 256);

        private int _expValue;
        private float _magnetRadius = 3.2f;
        private float _collectRadius = 0.55f;
        private float _moveSpeed = 10f;
        private float _bobSeed;
        private Transform _playerTransform;

        public static ExpGem Spawn(Vector3 position, int expValue)
        {
            ExpGem gem = Pool.Get();
            gem.transform.position = position;
            gem._expValue = expValue;
            gem._bobSeed = Random.Range(0f, Mathf.PI * 2f);
            return gem;
        }

        private static ExpGem CreatePooledInstance()
        {
            var go = new GameObject("ExpGem");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = PixelSpriteFactory.GetExpGemSprite();
            sr.material = PixelSpriteFactory.UnlitSpriteMaterial;
            sr.sortingOrder = 5;

            return go.AddComponent<ExpGem>();
        }

        public void OnSpawned()
        {
            transform.localScale = Vector3.one;
            _playerTransform = null;
        }

        public void OnDespawned()
        {
            _expValue = 0;
            _playerTransform = null;
        }

        private void Update()
        {
            if (GameManager.Instance == null || GameManager.Instance.IsGameOver)
            {
                return;
            }

            if (_playerTransform == null && PlayerController.Instance != null)
            {
                _playerTransform = PlayerController.Instance.transform;
            }

            if (_playerTransform == null)
            {
                return;
            }

            Vector2 toPlayer = _playerTransform.position - transform.position;
            float distSqr = toPlayer.sqrMagnitude;

            if (distSqr <= _collectRadius * _collectRadius)
            {
                GameEventBus.Publish(new ExpCollectedEvent(_expValue));
                Pool.Release(this);
                return;
            }

            float magnet = _magnetRadius;
            if (distSqr <= magnet * magnet)
            {
                Vector3 dir = toPlayer.normalized;
                transform.position += dir * (_moveSpeed * Time.deltaTime);
            }
            else
            {
                float scale = 0.92f + Mathf.Sin(Time.time * 5f + _bobSeed) * 0.08f;
                transform.localScale = new Vector3(scale, scale, 1f);
            }
        }
    }
}
