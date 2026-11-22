using System.Collections.Generic;
using UnityEngine;

namespace Roguelite.Prototype
{
    public sealed class Projectile : MonoBehaviour
    {
        private Vector2 _direction;
        private float _speed;
        private int _damage;
        private float _knockback;
        private float _lifetime;
        private float _hitRadius;
        private int _pierceRemaining;
        private bool _isFinisher;
        private readonly HashSet<EnemyController> _hitEnemies = new HashSet<EnemyController>();

        public static void Spawn(
            Vector3 position,
            Vector2 direction,
            float speed,
            int damage,
            float knockback,
            bool isFinisher,
            int pierce = 0)
        {
            var go = new GameObject(isFinisher ? "FinisherProjectile" : "AutoProjectile");
            go.transform.position = position;

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = isFinisher
                ? PixelSpriteFactory.GetFinisherProjectileSprite()
                : PixelSpriteFactory.GetAutoProjectileSprite();
            sr.material = PixelSpriteFactory.UnlitSpriteMaterial;
            sr.sortingOrder = 15;

            var proj = go.AddComponent<Projectile>();
            proj._direction = direction.normalized;
            proj._speed = speed;
            proj._damage = damage;
            proj._knockback = knockback;
            proj._lifetime = isFinisher ? 1.4f : 1.8f;
            proj._hitRadius = isFinisher ? 0.55f : 0.42f;
            proj._pierceRemaining = pierce;
            proj._isFinisher = isFinisher;

            float angle = Mathf.Atan2(proj._direction.y, proj._direction.x) * Mathf.Rad2Deg;
            go.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        private void Update()
        {
            _lifetime -= Time.deltaTime;
            if (_lifetime <= 0f)
            {
                Destroy(gameObject);
                return;
            }

            transform.position += (Vector3)(_direction * (_speed * Time.deltaTime));

            var enemies = EnemyController.ActiveEnemies;
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                EnemyController enemy = enemies[i];
                if (enemy == null || _hitEnemies.Contains(enemy))
                {
                    continue;
                }

                float hitDist = _hitRadius + enemy.HitRadius;
                Vector2 delta = enemy.transform.position - transform.position;
                if (delta.sqrMagnitude <= hitDist * hitDist)
                {
                    _hitEnemies.Add(enemy);
                    enemy.TakeDamage(_damage, _direction * _knockback, _isFinisher);

                    if (_pierceRemaining > 0)
                    {
                        _pierceRemaining--;
                    }
                    else
                    {
                        Destroy(gameObject);
                        return;
                    }
                }
            }
        }
    }
}
