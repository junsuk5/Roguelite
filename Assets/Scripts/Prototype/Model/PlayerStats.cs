using System;

namespace Roguelite.Prototype.Domain
{
    [Serializable]
    public sealed class PlayerStats
    {
        public float MoveSpeed { get; private set; } = 5.2f;
        public float DashSpeed { get; private set; } = 16.5f;
        public float DashDuration { get; private set; } = 0.16f;
        public float DashCooldown { get; private set; } = 1.6f;
        public float DashInvulnDuration { get; private set; } = 0.28f;

        public float AutoFireInterval { get; private set; } = 0.55f;
        public float AutoRange { get; private set; } = 11f;
        public int AutoDamage { get; private set; } = 12;
        public int ProjectileCount { get; private set; } = 1;
        public float ProjectileSpeed { get; private set; } = 13f;

        public float FinisherCooldown { get; private set; } = 1.8f;
        public float DashBoostWindow { get; private set; } = 1.4f;
        public int FinisherDamage { get; private set; } = 32;
        public float FinisherSlashRadius { get; private set; } = 2.6f;

        public void UpgradeFireRate(float multiplier)
        {
            AutoFireInterval = Math.Max(0.14f, AutoFireInterval * multiplier);
        }

        public void AddProjectileCount(int delta)
        {
            ProjectileCount = Math.Min(7, Math.Max(1, ProjectileCount + delta));
        }

        public void UpgradeDashCooldown(float multiplier)
        {
            DashCooldown = Math.Max(0.45f, DashCooldown * multiplier);
        }

        public void UpgradeFinisherPower(int bonusDamage, float bonusRadius)
        {
            FinisherDamage += bonusDamage;
            FinisherSlashRadius = Math.Min(4.5f, FinisherSlashRadius + bonusRadius);
            AutoDamage += (int)Math.Round(bonusDamage * 0.25f, MidpointRounding.AwayFromZero);
        }

        public void UpgradeMoveSpeed(float bonus)
        {
            MoveSpeed = Math.Min(9.5f, MoveSpeed + bonus);
        }
    }
}
