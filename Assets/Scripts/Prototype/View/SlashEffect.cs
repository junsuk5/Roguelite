using Roguelite.Prototype.Common;
using Roguelite.Prototype.Domain;
using UnityEngine;

namespace Roguelite.Prototype
{
    public sealed class SlashEffect : MonoBehaviour
    {
        private SpriteRenderer _renderer;
        private float _elapsed;
        private float _duration = 0.22f;
        private float _baseScale = 1.6f;

        public static void Spawn(Vector3 position, Vector2 direction, float radius, int damage, float knockback)
        {
            var go = new GameObject("StylishSlash");
            go.transform.position = position;

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            go.transform.rotation = Quaternion.Euler(0f, 0f, angle);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = PixelSpriteFactory.GetSlashArcSprite();
            sr.material = PixelSpriteFactory.UnlitSpriteMaterial;
            sr.sortingOrder = 22;

            var slash = go.AddComponent<SlashEffect>();
            slash._renderer = sr;
            slash._baseScale = radius * 1.15f;
            go.transform.localScale = Vector3.one * slash._baseScale;

            var enemies = EnemyController.ActiveEnemies;
            Vector2 forward = direction.normalized;
            int hitCount = 0;

            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                EnemyController enemy = enemies[i];
                if (enemy == null)
                {
                    continue;
                }

                Vector2 toEnemy = enemy.transform.position - position;
                float dist = toEnemy.magnitude;
                if (dist > radius + enemy.HitRadius)
                {
                    continue;
                }

                // Wide 180-degree front arc + close-range 360-degree hit
                bool inArc = dist <= 1.25f || Vector2.Dot(forward, toEnemy.normalized) >= -0.25f;
                if (!inArc)
                {
                    continue;
                }

                Vector2 pushDir = dist > 0.01f ? toEnemy.normalized : forward;
                enemy.TakeDamage(damage, pushDir * knockback, true);
                hitCount++;
            }

            if (hitCount > 0)
            {
                GameEventBus.Publish(new HitstopRequestedEvent(0.045f));
                GameEventBus.Publish(new CameraShakeRequestedEvent(0.24f));
            }
            else
            {
                GameEventBus.Publish(new CameraShakeRequestedEvent(0.10f));
            }
        }

        private void Update()
        {
            _elapsed += Time.deltaTime;
            float t = _elapsed / _duration;
            if (t >= 1f)
            {
                Destroy(gameObject);
                return;
            }

            float scale = Mathf.Lerp(_baseScale * 0.85f, _baseScale * 1.2f, t);
            transform.localScale = new Vector3(scale, scale, 1f);

            if (_renderer != null)
            {
                Color c = Color.white;
                c.a = 1f - t * t;
                _renderer.color = c;
            }
        }
    }
}
