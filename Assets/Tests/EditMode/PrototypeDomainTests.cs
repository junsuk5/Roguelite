using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Roguelite.Prototype;
using Roguelite.Prototype.Domain;

namespace Roguelite.Prototype.Tests.EditMode
{
    public sealed class PrototypeDomainTests
    {
        [Test]
        public void ProgressionModel_AddExperience_LevelsUpAndCarriesRemainder()
        {
            var model = new ProgressionModel(initialMaxHp: 100, initialExpToNextLevel: 40);

            bool leveledFirst = model.AddExperience(30);
            Assert.IsFalse(leveledFirst);
            Assert.AreEqual(1, model.Level);
            Assert.AreEqual(30, model.CurrentExp);

            bool leveledSecond = model.AddExperience(25);
            Assert.IsTrue(leveledSecond);
            Assert.AreEqual(2, model.Level);
            Assert.AreEqual(15, model.CurrentExp);
            Assert.Greater(model.ExpToNextLevel, 40);
        }

        [Test]
        public void ProgressionModel_ApplyDamage_ClampsToZeroAndTriggersGameOver()
        {
            var model = new ProgressionModel(initialMaxHp: 50);

            Assert.IsFalse(model.ApplyDamage(20));
            Assert.AreEqual(30, model.CurrentHp);
            Assert.IsFalse(model.IsGameOver);

            Assert.IsTrue(model.ApplyDamage(999));
            Assert.AreEqual(0, model.CurrentHp);
            Assert.IsTrue(model.IsGameOver);

            // Further experience or healing ignored after game over
            Assert.IsFalse(model.AddExperience(100));
        }

        [Test]
        public void ProgressionModel_IncreaseMaxHpAndHeal_RespectsNewCap()
        {
            var model = new ProgressionModel(initialMaxHp: 100);
            model.ApplyDamage(40); // HP = 60

            model.IncreaseMaxHpAndHeal(20, 35); // Max = 120, HP = 95
            Assert.AreEqual(120, model.MaxHp);
            Assert.AreEqual(95, model.CurrentHp);

            model.IncreaseMaxHpAndHeal(10, 100); // Max = 130, HP clamped to 130
            Assert.AreEqual(130, model.MaxHp);
            Assert.AreEqual(130, model.CurrentHp);
        }

        [Test]
        public void PlayerStats_Upgrades_ApplyExpectedClamps()
        {
            var stats = new PlayerStats();

            for (int i = 0; i < 20; i++)
            {
                stats.UpgradeFireRate(0.75f);
                stats.AddProjectileCount(1);
                stats.UpgradeDashCooldown(0.75f);
                stats.UpgradeMoveSpeed(1.0f);
                stats.UpgradeFinisherPower(14, 0.5f);
            }

            Assert.AreEqual(0.14f, stats.AutoFireInterval, 0.0001f);
            Assert.AreEqual(7, stats.ProjectileCount);
            Assert.AreEqual(0.45f, stats.DashCooldown, 0.0001f);
            Assert.AreEqual(9.5f, stats.MoveSpeed, 0.0001f);
            Assert.AreEqual(4.5f, stats.FinisherSlashRadius, 0.0001f);
            Assert.Greater(stats.FinisherDamage, 32);
        }

        [Test]
        public void UpgradeSystem_RollChoices_ReturnsUniqueOptionsDeterministically()
        {
            List<UpgradeOption> firstRun = UpgradeSystem.RollChoices(3, new Random(12345));
            List<UpgradeOption> secondRun = UpgradeSystem.RollChoices(3, new Random(12345));

            Assert.AreEqual(3, firstRun.Count);
            Assert.AreEqual(3, firstRun.Select(o => o.Type).Distinct().Count());
            CollectionAssert.AreEqual(
                firstRun.Select(o => o.Type).ToArray(),
                secondRun.Select(o => o.Type).ToArray());
        }

        [Test]
        public void WaveFormula_ScalesWithinSafeBounds()
        {
            float earlyInterval = WaveFormula.ComputeSpawnInterval(1.15f, 0.32f, 0f);
            float lateInterval = WaveFormula.ComputeSpawnInterval(1.15f, 0.32f, 500f);

            Assert.AreEqual(1.15f, earlyInterval, 0.0001f);
            Assert.AreEqual(0.32f, lateInterval, 0.0001f);

            float earlyCharger = WaveFormula.ComputeChargerChance(0f);
            float lateCharger = WaveFormula.ComputeChargerChance(1000f);
            Assert.AreEqual(0.12f, earlyCharger, 0.0001f);
            Assert.AreEqual(1.0f, lateCharger, 0.0001f);

            Assert.AreEqual(1, WaveFormula.ComputeBatchCount(10f));
            Assert.AreEqual(2, WaveFormula.ComputeBatchCount(60f));
            Assert.Greater(WaveFormula.ComputeDifficultyScale(60f), 1f);
        }

        [Test]
        public void UpgradeEffects_Strategy_ApplyExpectedChangesWithoutSwitch()
        {
            var stats = new PlayerStats();
            var progression = new ProgressionModel(initialMaxHp: 100);
            progression.ApplyDamage(40); // HP = 60

            int initialProjectiles = stats.ProjectileCount;
            float initialInterval = stats.AutoFireInterval;
            float initialDashCooldown = stats.DashCooldown;
            float initialMoveSpeed = stats.MoveSpeed;
            int initialFinisherDamage = stats.FinisherDamage;

            new ExtraProjectileUpgradeEffect(2).Apply(stats, progression);
            new AttackSpeedUpgradeEffect(0.8f).Apply(stats, progression);
            new DashCooldownUpgradeEffect(0.75f).Apply(stats, progression);
            new MoveSpeedUpgradeEffect(1.25f).Apply(stats, progression);
            new FinisherPowerUpgradeEffect(10, 0.25f).Apply(stats, progression);
            new MaxHpHealUpgradeEffect(20, 30).Apply(stats, progression);

            Assert.AreEqual(initialProjectiles + 2, stats.ProjectileCount);
            Assert.AreEqual(initialInterval * 0.8f, stats.AutoFireInterval, 0.0001f);
            Assert.AreEqual(initialDashCooldown * 0.75f, stats.DashCooldown, 0.0001f);
            Assert.AreEqual(initialMoveSpeed + 1.25f, stats.MoveSpeed, 0.0001f);
            Assert.AreEqual(initialFinisherDamage + 10, stats.FinisherDamage);
            Assert.AreEqual(120, progression.MaxHp);
            Assert.AreEqual(90, progression.CurrentHp);
        }

        [Test]
        public void EnemyConfig_Create_ReturnsDistinctScaledConfigs()
        {
            EnemyConfig chaser = EnemyConfig.Create(EnemyKind.Chaser, 1.5f);
            EnemyConfig charger = EnemyConfig.Create(EnemyKind.Charger, 1.5f);

            Assert.Greater(charger.MaxHp, chaser.MaxHp);
            Assert.Greater(charger.ExpValue, chaser.ExpValue);
            Assert.Greater(chaser.MoveSpeed, 2.55f);
        }

        [Test]
        public void ProgressionModel_AddExperience_ZeroOrNegativeIsIgnored()
        {
            var model = new ProgressionModel(initialMaxHp: 100, initialExpToNextLevel: 40);

            Assert.IsFalse(model.AddExperience(0));
            Assert.IsFalse(model.AddExperience(-25));
            Assert.AreEqual(0, model.CurrentExp);
            Assert.AreEqual(1, model.Level);
        }

        [Test]
        public void UpgradeSystem_RollChoices_ExceedingPoolSizeReturnsFullUniquePool()
        {
            List<UpgradeOption> choices = UpgradeSystem.RollChoices(99, new Random(777));

            Assert.AreEqual(6, choices.Count);
            Assert.AreEqual(6, choices.Select(o => o.Type).Distinct().Count());
        }
    }
}
