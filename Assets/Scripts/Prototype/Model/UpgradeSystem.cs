using System;
using System.Collections.Generic;
using Roguelite.Prototype.Domain;

namespace Roguelite.Prototype
{
    public enum UpgradeType
    {
        AttackSpeed,
        ExtraProjectile,
        DashCooldown,
        StylishFinisherPower,
        MoveSpeed,
        MaxHpHeal
    }

    public interface IUpgradeEffect
    {
        void Apply(PlayerStats stats, ProgressionModel progression);
    }

    public sealed class AttackSpeedUpgradeEffect : IUpgradeEffect
    {
        private readonly float _intervalMultiplier;

        public AttackSpeedUpgradeEffect(float intervalMultiplier = 0.78f)
        {
            _intervalMultiplier = intervalMultiplier;
        }

        public void Apply(PlayerStats stats, ProgressionModel progression)
        {
            stats?.UpgradeFireRate(_intervalMultiplier);
        }
    }

    public sealed class ExtraProjectileUpgradeEffect : IUpgradeEffect
    {
        private readonly int _delta;

        public ExtraProjectileUpgradeEffect(int delta = 1)
        {
            _delta = delta;
        }

        public void Apply(PlayerStats stats, ProgressionModel progression)
        {
            stats?.AddProjectileCount(_delta);
        }
    }

    public sealed class DashCooldownUpgradeEffect : IUpgradeEffect
    {
        private readonly float _cooldownMultiplier;

        public DashCooldownUpgradeEffect(float cooldownMultiplier = 0.75f)
        {
            _cooldownMultiplier = cooldownMultiplier;
        }

        public void Apply(PlayerStats stats, ProgressionModel progression)
        {
            stats?.UpgradeDashCooldown(_cooldownMultiplier);
        }
    }

    public sealed class FinisherPowerUpgradeEffect : IUpgradeEffect
    {
        private readonly int _bonusDamage;
        private readonly float _bonusRadius;

        public FinisherPowerUpgradeEffect(int bonusDamage = 14, float bonusRadius = 0.35f)
        {
            _bonusDamage = bonusDamage;
            _bonusRadius = bonusRadius;
        }

        public void Apply(PlayerStats stats, ProgressionModel progression)
        {
            stats?.UpgradeFinisherPower(_bonusDamage, _bonusRadius);
        }
    }

    public sealed class MoveSpeedUpgradeEffect : IUpgradeEffect
    {
        private readonly float _bonus;

        public MoveSpeedUpgradeEffect(float bonus = 0.75f)
        {
            _bonus = bonus;
        }

        public void Apply(PlayerStats stats, ProgressionModel progression)
        {
            stats?.UpgradeMoveSpeed(_bonus);
        }
    }

    public sealed class MaxHpHealUpgradeEffect : IUpgradeEffect
    {
        private readonly int _maxHpBonus;
        private readonly int _healAmount;

        public MaxHpHealUpgradeEffect(int maxHpBonus = 20, int healAmount = 35)
        {
            _maxHpBonus = maxHpBonus;
            _healAmount = healAmount;
        }

        public void Apply(PlayerStats stats, ProgressionModel progression)
        {
            progression?.IncreaseMaxHpAndHeal(_maxHpBonus, _healAmount);
        }
    }

    public readonly struct UpgradeOption
    {
        public readonly UpgradeType Type;
        public readonly string Title;
        public readonly string Description;
        public readonly IUpgradeEffect Effect;

        public UpgradeOption(UpgradeType type, string title, string description, IUpgradeEffect effect = null)
        {
            Type = type;
            Title = title;
            Description = description;
            Effect = effect ?? CreateDefaultEffect(type);
        }

        public void Apply(PlayerStats stats, ProgressionModel progression)
        {
            Effect?.Apply(stats, progression);
        }

        private static IUpgradeEffect CreateDefaultEffect(UpgradeType type)
        {
            return type switch
            {
                UpgradeType.AttackSpeed => new AttackSpeedUpgradeEffect(),
                UpgradeType.ExtraProjectile => new ExtraProjectileUpgradeEffect(),
                UpgradeType.DashCooldown => new DashCooldownUpgradeEffect(),
                UpgradeType.StylishFinisherPower => new FinisherPowerUpgradeEffect(),
                UpgradeType.MoveSpeed => new MoveSpeedUpgradeEffect(),
                UpgradeType.MaxHpHeal => new MaxHpHealUpgradeEffect(),
                _ => null
            };
        }
    }

    public static class UpgradeSystem
    {
        private static readonly UpgradeOption[] Pool =
        {
            new UpgradeOption(UpgradeType.AttackSpeed, "RAPID FIRE", "Auto-attack fire rate +22%", new AttackSpeedUpgradeEffect(0.78f)),
            new UpgradeOption(UpgradeType.ExtraProjectile, "MULTI SHOT", "Auto-attack projectiles +1", new ExtraProjectileUpgradeEffect(1)),
            new UpgradeOption(UpgradeType.DashCooldown, "PHANTOM STEP", "Dash cooldown -25%", new DashCooldownUpgradeEffect(0.75f)),
            new UpgradeOption(UpgradeType.StylishFinisherPower, "BLADE SURGE", "Finisher damage +14 & slash radius +0.35", new FinisherPowerUpgradeEffect(14, 0.35f)),
            new UpgradeOption(UpgradeType.MoveSpeed, "WIND WALKER", "Move speed +0.75", new MoveSpeedUpgradeEffect(0.75f)),
            new UpgradeOption(UpgradeType.MaxHpHeal, "VITALITY", "Max HP +20 & heal 35 HP", new MaxHpHealUpgradeEffect(20, 35))
        };

        public static List<UpgradeOption> RollChoices(int count = 3)
        {
            return RollChoices(count, null);
        }

        public static List<UpgradeOption> RollChoices(int count, Random rng)
        {
            var indices = new List<int>(Pool.Length);
            for (int i = 0; i < Pool.Length; i++)
            {
                indices.Add(i);
            }

            var result = new List<UpgradeOption>(count);
            int pickCount = Math.Min(count, indices.Count);
            Random activeRng = rng ?? new Random(Guid.NewGuid().GetHashCode());
            for (int i = 0; i < pickCount; i++)
            {
                int rand = activeRng.Next(0, indices.Count);
                result.Add(Pool[indices[rand]]);
                indices.RemoveAt(rand);
            }

            return result;
        }
    }
}
