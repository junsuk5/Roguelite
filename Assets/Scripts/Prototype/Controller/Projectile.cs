using System.Collections.Generic;
using Roguelite.Prototype.Common;
using UnityEngine;

namespace Roguelite.Prototype
{
    public sealed class Projectile : MonoBehaviour, IPoolable
    {
        private static readonly ComponentPool<Projectile> Pool = new ComponentPool<Projectile>(
            CreatePooledInstance,
            defaultCapacity: 32,
            maxSize: 256);

        private SpriteRenderer _renderer;
        private Vector2 _direction;
        private float _speed;
        private int _damage;
        private float _knockback;
        private float _lifetime;
        private float _hitRadius;
        private int _pierceRemaining;
        private bool _isFinisher;
        private readonly HashSet<EnemyController> _hitEnemies = new HashSet<EnemyController>();

        public static Projectile Spawn(
            Vector3 position,
            Vector2 direction,
            float speed,
            int damage,
            float knockback,
            bool isFinisher,
            int pierce = 0)
        {
            Projectile proj = Pool.Get();
            proj.gameObject.name = isFinisher ? "FinisherProjectile" : "AutoProjectile";
            proj.transform.position = position;

            proj._renderer.sprite = isFinisher
                ? PixelSpriteFactory.GetFinisherProjectileSprite()
                : PixelSpriteFactory.GetAutoProjectileSprite();

            proj._direction = direction.normalized;
            proj._speed = speed;
            proj._damage = damage;
            proj._knockback = knockback;
            proj._lifetime = isFinisher ? 1.4f : 1.8f;
            proj._hitRadius = isFinisher ? 0.55f : 0.42f;
            proj._pierceRemaining = pierce;
            proj._isFinisher = isFinisher;

            float angle = Mathf.Atan2(proj._direction.y, proj._direction.x) * Mathf.Rad2Deg;
            proj.transform.rotation = Quaternion.Euler(0f, 0f, angle);
            return proj;
        }

        private static Projectile CreatePooledInstance()
        {
            var go = new GameObject("Projectile");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.material = PixelSpriteFactory.UnlitSpriteMaterial;
            sr.sortingOrder = 15;

            Projectile proj = go.AddComponent<Projectile>();
            proj._renderer = sr;
            return proj;
        }

        public void OnSpawned()
        {
            _hitEnemies.Clear();
        }

        public void OnDespawned()
        {
            _hitEnemies.Clear();
        }

        private void Update()
        {
            _lifetime -= Time.deltaTime;
            if (_lifetime <= 0f)
            {
                Pool.Release(this);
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
                        Pool.Release(this);
                        return;
                    }
                }
            }
        }
    }
}
