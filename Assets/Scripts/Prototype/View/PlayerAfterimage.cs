using Roguelite.Prototype.Common;
using UnityEngine;

namespace Roguelite.Prototype
{
    public sealed class PlayerAfterimage : MonoBehaviour, IPoolable
    {
        private static readonly ComponentPool<PlayerAfterimage> Pool = new ComponentPool<PlayerAfterimage>(
            CreatePooledInstance,
            defaultCapacity: 12,
            maxSize: 64);

        private SpriteRenderer _renderer;
        private float _elapsed;
        private const float Duration = 0.22f;

        public static void Spawn(Vector3 position, Sprite sprite, bool flipX)
        {
            PlayerAfterimage ghost = Pool.Get();
            ghost.transform.position = position;
            ghost._renderer.sprite = sprite != null ? sprite : PixelSpriteFactory.GetPlayerSprite();
            ghost._renderer.flipX = flipX;
            ghost._renderer.color = new Color(0.30f, 0.90f, 1.00f, 0.65f);
        }

        private static PlayerAfterimage CreatePooledInstance()
        {
            var go = new GameObject("DashAfterimage");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.material = PixelSpriteFactory.UnlitSpriteMaterial;
            sr.sortingOrder = 18;
            PlayerAfterimage view = go.AddComponent<PlayerAfterimage>();
            view._renderer = sr;
            return view;
        }

        public void OnSpawned()
        {
            _elapsed = 0f;
        }

        public void OnDespawned()
        {
            _elapsed = 0f;
        }

        private void Update()
        {
            _elapsed += Time.deltaTime;
            float t = _elapsed / Duration;
            if (t >= 1f)
            {
                Pool.Release(this);
                return;
            }

            if (_renderer != null)
            {
                Color c = _renderer.color;
                c.a = Mathf.Lerp(0.65f, 0f, t);
                _renderer.color = c;
            }
        }
    }
}
