using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using Roguelite.Prototype;
using Roguelite.Prototype.Domain;
using UnityEngine;
using UnityEngine.TestTools;

namespace Roguelite.Prototype.Tests.PlayMode
{
    public sealed class PrototypePlayModeTests
    {
        private readonly List<GameObject> _createdObjects = new List<GameObject>();

        private sealed class FakePlayerInput : IPlayerInput
        {
            public Vector2 Move { get; set; }
            public bool DashPressed { get; set; }
            public bool KeyboardFinisherPressed { get; set; }
            public bool MouseFinisherPressed { get; set; }

            public bool TryGetMouseAimWorldPosition(Camera camera, out Vector3 worldPos)
            {
                worldPos = Vector3.right * 3f;
                return true;
            }
        }

        [SetUp]
        public void SetUp()
        {
            Time.timeScale = 1f;
            EnemyController.ActiveEnemies.Clear();
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            EnemyController.ActiveEnemies.Clear();

            for (int i = _createdObjects.Count - 1; i >= 0; i--)
            {
                if (_createdObjects[i] != null)
                {
                    Object.DestroyImmediate(_createdObjects[i]);
                }
            }

            _createdObjects.Clear();

            foreach (EnemyController enemy in Object.FindObjectsByType<EnemyController>(FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(enemy.gameObject);
            }

            foreach (ExpGem gem in Object.FindObjectsByType<ExpGem>(FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(gem.gameObject);
            }

            foreach (Projectile proj in Object.FindObjectsByType<Projectile>(FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(proj.gameObject);
            }

            foreach (SlashEffect slash in Object.FindObjectsByType<SlashEffect>(FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(slash.gameObject);
            }

            foreach (DamagePopup popup in Object.FindObjectsByType<DamagePopup>(FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(popup.gameObject);
            }
        }

        private GameManager CreateGameManager()
        {
            var go = new GameObject("TestGameManager");
            _createdObjects.Add(go);
            return go.AddComponent<GameManager>();
        }

        private PlayerController CreatePlayer(IPlayerInput fakeInput)
        {
            var go = new GameObject("TestPlayer");
            _createdObjects.Add(go);
            PlayerController player = go.AddComponent<PlayerController>();
            player.SetInputSource(fakeInput);
            return player;
        }

        [UnityTest]
        public IEnumerator DashInput_ActivatesInvulnerabilityAndDashBoostWindow()
        {
            CreateGameManager();
            var fakeInput = new FakePlayerInput { Move = Vector2.right, DashPressed = true };
            PlayerController player = CreatePlayer(fakeInput);

            yield return null;

            Assert.IsTrue(player.IsDashing);
            Assert.IsTrue(player.IsInvulnerable);
            Assert.IsTrue(player.IsDashBoostReady);
        }

        [UnityTest]
        public IEnumerator EnemyKilled_IncrementsKillCountAndSpawnsExpGem()
        {
            GameManager gm = CreateGameManager();
            CreatePlayer(new FakePlayerInput());

            EnemyController enemy = EnemyController.Spawn(EnemyKind.Chaser, new Vector3(4f, 0f, 0f), 1f);
            Assert.AreEqual(1, EnemyController.ActiveEnemies.Count);

            enemy.TakeDamage(999, Vector2.right, false);
            yield return null;

            Assert.AreEqual(0, EnemyController.ActiveEnemies.Count);
            Assert.AreEqual(1, gm.KillCount);
            Assert.AreEqual(1, Object.FindObjectsByType<ExpGem>(FindObjectsSortMode.None).Length);
        }

        [UnityTest]
        public IEnumerator LevelUp_PausesGameAndSelectUpgrade_ResumesAndAppliesStat()
        {
            GameManager gm = CreateGameManager();
            PlayerController player = CreatePlayer(new FakePlayerInput());

            List<UpgradeOption> offered = null;
            gm.OnLevelUpOffered += options => offered = options;

            gm.AddExperience(100);
            yield return null;

            Assert.IsTrue(gm.IsLevelUpPaused);
            Assert.AreEqual(0f, Time.timeScale);
            Assert.IsNotNull(offered);
            Assert.AreEqual(3, offered.Count);

            int beforeProjectiles = player.Stats.ProjectileCount;
            gm.SelectUpgrade(new UpgradeOption(UpgradeType.ExtraProjectile, "MULTI SHOT", "+1"));
            yield return null;

            Assert.IsFalse(gm.IsLevelUpPaused);
            Assert.AreEqual(1f, Time.timeScale);
            Assert.AreEqual(beforeProjectiles + 1, player.Stats.ProjectileCount);
        }

        [UnityTest]
        public IEnumerator PlayerHpZero_TriggersGameOverAndPausesTime()
        {
            GameManager gm = CreateGameManager();
            bool gameOverFired = false;
            gm.OnGameOver += () => gameOverFired = true;

            gm.DamagePlayer(999);
            yield return null;

            Assert.IsTrue(gm.IsGameOver);
            Assert.IsTrue(gameOverFired);
            Assert.AreEqual(0, gm.CurrentHp);
            Assert.AreEqual(0f, Time.timeScale);
        }
    }
}
