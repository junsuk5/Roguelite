using System.Collections.Generic;
using UnityEngine;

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

    public readonly struct UpgradeOption
    {
        public readonly UpgradeType Type;
        public readonly string Title;
        public readonly string Description;

        public UpgradeOption(UpgradeType type, string title, string description)
        {
            Type = type;
            Title = title;
            Description = description;
        }
    }

    public static class UpgradeSystem
    {
        private static readonly UpgradeOption[] Pool =
        {
            new UpgradeOption(UpgradeType.AttackSpeed, "RAPID FIRE", "Auto-attack fire rate +22%"),
            new UpgradeOption(UpgradeType.ExtraProjectile, "MULTI SHOT", "Auto-attack projectiles +1"),
            new UpgradeOption(UpgradeType.DashCooldown, "PHANTOM STEP", "Dash cooldown -25%"),
            new UpgradeOption(UpgradeType.StylishFinisherPower, "BLADE SURGE", "Finisher damage +14 & slash radius +0.35"),
            new UpgradeOption(UpgradeType.MoveSpeed, "WIND WALKER", "Move speed +0.75"),
            new UpgradeOption(UpgradeType.MaxHpHeal, "VITALITY", "Max HP +20 & heal 35 HP")
        };

        public static List<UpgradeOption> RollChoices(int count = 3)
        {
            return RollChoices(count, null);
        }

        public static List<UpgradeOption> RollChoices(int count, System.Random rng)
        {
            var indices = new List<int>(Pool.Length);
            for (int i = 0; i < Pool.Length; i++)
            {
                indices.Add(i);
            }

            var result = new List<UpgradeOption>(count);
            int pickCount = Mathf.Min(count, indices.Count);
            for (int i = 0; i < pickCount; i++)
            {
                int rand = rng != null ? rng.Next(0, indices.Count) : Random.Range(0, indices.Count);
                result.Add(Pool[indices[rand]]);
                indices.RemoveAt(rand);
            }

            return result;
        }
    }
}
