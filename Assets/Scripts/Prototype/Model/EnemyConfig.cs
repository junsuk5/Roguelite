using System;

namespace Roguelite.Prototype.Domain
{
    public enum EnemyKind
    {
        Chaser,
        Charger
    }

    public readonly struct EnemyConfig
    {
        public readonly int MaxHp;
        public readonly float MoveSpeed;
        public readonly int ContactDamage;
        public readonly int ExpValue;
        public readonly float HitRadius;

        public EnemyConfig(int maxHp, float moveSpeed, int contactDamage, int expValue, float hitRadius)
        {
            MaxHp = maxHp;
            MoveSpeed = moveSpeed;
            ContactDamage = contactDamage;
            ExpValue = expValue;
            HitRadius = hitRadius;
        }

        public static EnemyConfig Create(EnemyKind kind, float difficultyScale)
        {
            float safeScale = Math.Max(0.1f, difficultyScale);
            return kind switch
            {
                EnemyKind.Chaser => new EnemyConfig(
                    maxHp: (int)Math.Round(24f * safeScale, MidpointRounding.AwayFromZero),
                    moveSpeed: 2.55f + Math.Min(1.2f, (safeScale - 1f) * 0.45f),
                    contactDamage: 10,
                    expValue: 12,
                    hitRadius: 0.46f),
                EnemyKind.Charger => new EnemyConfig(
                    maxHp: (int)Math.Round(34f * safeScale, MidpointRounding.AwayFromZero),
                    moveSpeed: 2.95f + Math.Min(1.3f, (safeScale - 1f) * 0.5f),
                    contactDamage: 15,
                    expValue: 22,
                    hitRadius: 0.48f),
                _ => new EnemyConfig(24, 2.5f, 10, 10, 0.45f)
            };
        }
    }
}
