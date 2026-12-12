using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using Roguelite.Prototype;
using Roguelite.Prototype.Common;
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
            PoolRegistry.ClearAll();
            GameEventBus.ClearAll();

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

        [UnityTest]
        public IEnumerator PlayerCompositeHierarchy_CreatesVisualWeaponPivotAndShadowChildren()
        {
            CreateGameManager();
            PlayerController player = CreatePlayer(new FakePlayerInput());

            yield return null;

            Assert.IsNotNull(player.VisualTransform);
            Assert.IsNotNull(player.VisualTransform.GetComponent<SpriteRenderer>());
            Assert.IsNull(player.GetComponent<SpriteRenderer>(), "Root should not hold SpriteRenderer directly.");
            Assert.IsNotNull(player.WeaponPivot);
            Assert.IsNotNull(player.MuzzlePoint);
            Assert.AreSame(player.WeaponPivot, player.MuzzlePoint.parent);
            Assert.IsNotNull(player.ShadowTransform);
            Assert.IsNotNull(player.ShadowTransform.GetComponent<SpriteRenderer>());
        }

        [UnityTest]
        public IEnumerator ProjectilePool_ReuseResetsHitEnemies_CanHitSameEnemyAgain()
        {
            CreateGameManager();
            CreatePlayer(new FakePlayerInput());

            EnemyController enemy = EnemyController.Spawn(EnemyKind.Chaser, new Vector3(2f, 0f, 0f), 10f);
            int initialHp = enemy.CurrentHp;

            Projectile first = Projectile.Spawn(new Vector3(2f, 0f, 0f), Vector2.right, 0f, 10, 0f, false, pierce: 0);
            yield return null;

            Assert.AreEqual(initialHp - 10, enemy.CurrentHp);
            Assert.IsFalse(first.gameObject.activeSelf);

            Projectile reused = Projectile.Spawn(enemy.transform.position, Vector2.right, 0f, 10, 0f, false, pierce: 0);
            Assert.AreSame(first, reused);
            Assert.IsTrue(reused.gameObject.activeSelf);

            yield return null;

            Assert.AreEqual(initialHp - 20, enemy.CurrentHp);
            Assert.IsFalse(reused.gameObject.activeSelf);
        }

        [UnityTest]
        public IEnumerator ExpGemPool_CollectAndReuse_ResetsActiveStatePositionAndScale()
        {
            GameManager gm = CreateGameManager();
            PlayerController player = CreatePlayer(new FakePlayerInput());
            player.transform.position = Vector3.zero;

            ExpGem first = ExpGem.Spawn(new Vector3(0.1f, 0f, 0f), 15);
            first.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
            yield return null;

            Assert.AreEqual(15, gm.CurrentExp);
            Assert.IsFalse(first.gameObject.activeSelf);

            Vector3 respawnPos = new Vector3(8f, 3f, 0f);
            ExpGem reused = ExpGem.Spawn(respawnPos, 20);

            Assert.AreSame(first, reused);
            Assert.IsTrue(reused.gameObject.activeSelf);
            Assert.AreEqual(respawnPos, reused.transform.position);
            Assert.AreEqual(Vector3.one, reused.transform.localScale);
        }

        [UnityTest]
        public IEnumerator DamagePopupPool_ExpireAndReuse_ResetsAlphaPositionAndText()
        {
            DamagePopup first = DamagePopup.Spawn(Vector3.zero, 12, false);
            TextMesh tm = first.GetComponent<TextMesh>();
            Assert.IsNotNull(tm);

            float waited = 0f;
            while (first.gameObject.activeSelf && waited < 1.2f)
            {
                waited += Time.deltaTime;
                yield return null;
            }

            Assert.IsFalse(first.gameObject.activeSelf);

            Vector3 newOrigin = new Vector3(6f, 2f, 0f);
            DamagePopup reused = DamagePopup.Spawn(newOrigin, 46, true);

            Assert.AreSame(first, reused);
            Assert.IsTrue(reused.gameObject.activeSelf);
            Assert.AreEqual("46!", tm.text);
            Assert.AreEqual(1f, tm.color.a, 0.001f);
            Assert.AreEqual(newOrigin.x, reused.transform.position.x, 0.25f);
        }

        [UnityTest]
        public IEnumerator PoolRegistry_ClearAll_DestroysPooledInactiveObjects()
        {
            CreateGameManager();
            PlayerController player = CreatePlayer(new FakePlayerInput());
            player.transform.position = Vector3.zero;

            ExpGem gem = ExpGem.Spawn(Vector3.zero, 10);
            yield return null;

            Assert.IsFalse(gem.gameObject.activeSelf);

            PoolRegistry.ClearAll();
            yield return null;

            Assert.IsTrue(gem == null);
            Assert.AreEqual(0, Object.FindObjectsByType<ExpGem>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length);
        }

        [UnityTest]
        public IEnumerator StylishFinisher_NormalVsDashBoost_AppliesDamageRadiusAndCooldownMultipliers()
        {
            CreateGameManager();
            var fakeInput = new FakePlayerInput { Move = Vector2.right };
            PlayerController player = CreatePlayer(fakeInput);
            player.transform.position = Vector3.zero;

            // Slash spawns at +0.4 on X.
            // Normal reach = 0.4 + 2.6 + 0.46 (enemy HitRadius) = 3.46
            // Boosted reach = 0.4 + (2.6 * 1.25) + 0.46 = 4.11
            EnemyController nearEnemy = EnemyController.Spawn(EnemyKind.Chaser, new Vector3(2.0f, 0f, 0f), 10f);
            EnemyController midRangeEnemy = EnemyController.Spawn(EnemyKind.Chaser, new Vector3(3.8f, 0f, 0f), 10f);

            int nearStartHp = nearEnemy.CurrentHp;
            int midStartHp = midRangeEnemy.CurrentHp;

            // 1) Normal finisher
            player.TryTriggerStylishFinisher(false);

            int expectedNormalDamage = player.Stats.FinisherDamage;
            Assert.AreEqual(nearStartHp - expectedNormalDamage, nearEnemy.CurrentHp);
            Assert.AreEqual(midStartHp, midRangeEnemy.CurrentHp, "Normal slash should not reach 3.8f.");
            Assert.AreEqual(0f, player.FinisherCooldownNormalized, 0.001f);

            // 2) Trigger dash to enable Dash Boost window while finisher is on full cooldown
            fakeInput.DashPressed = true;
            yield return null;
            fakeInput.DashPressed = false;
            Assert.IsTrue(player.IsDashBoostReady);

            int midHpBeforeBoost = midRangeEnemy.CurrentHp;
            player.TryTriggerStylishFinisher(false);

            int expectedBoostedDamage = Mathf.RoundToInt(player.Stats.FinisherDamage * 1.45f);
            Assert.AreEqual(midHpBeforeBoost - expectedBoostedDamage, midRangeEnemy.CurrentHp, "Boosted slash should reach 3.8f with 1.45x damage.");
            Assert.IsFalse(player.IsDashBoostReady);
            Assert.GreaterOrEqual(player.FinisherCooldownNormalized, 0.54f, "Boosted finisher should clamp remaining cooldown to <= 45%.");
        }

        [UnityTest]
        public IEnumerator PlayerTakeDamage_DuringInvulnerability_IgnoresAdditionalDamage()
        {
            GameManager gm = CreateGameManager();
            PlayerController player = CreatePlayer(new FakePlayerInput());

            player.TryTakeDamage(20, Vector2.left);
            Assert.AreEqual(80, gm.CurrentHp);
            Assert.IsTrue(player.IsInvulnerable);

            player.TryTakeDamage(20, Vector2.left);
            Assert.AreEqual(80, gm.CurrentHp);

            yield return null;
        }

        [UnityTest]
        public IEnumerator GameEventBus_AfterSubscriberDestroyed_PublishDoesNotThrow()
        {
            GameManager gm = CreateGameManager();
            var camGo = new GameObject("TestCamera");
            _createdObjects.Add(camGo);
            camGo.AddComponent<Camera>();
            PixelCameraController camController = camGo.AddComponent<PixelCameraController>();

            yield return null;

            Object.DestroyImmediate(gm.gameObject);
            Object.DestroyImmediate(camController.gameObject);

            Assert.DoesNotThrow(() =>
            {
                GameEventBus.Publish(new EnemyKilledEvent());
                GameEventBus.Publish(new ExpCollectedEvent(15));
                GameEventBus.Publish(new HitstopRequestedEvent(0.05f));
                GameEventBus.Publish(new CameraShakeRequestedEvent(0.3f));
            });
        }

        [UnityTest]
        public IEnumerator WaveSpawner_RespectsMaxActiveEnemiesAndStopsOnGameOver()
        {
            GameManager gm = CreateGameManager();
            CreatePlayer(new FakePlayerInput());

            var spawnerGo = new GameObject("TestWaveSpawner");
            _createdObjects.Add(spawnerGo);
            WaveSpawner spawner = spawnerGo.AddComponent<WaveSpawner>();
            spawner.Configure(baseInterval: 0.02f, minInterval: 0.02f, maxEnemies: 5);

            // Start() spawns 4 opening enemies; let Update() run for several frames to hit the cap of 5
            for (int i = 0; i < 10; i++)
            {
                yield return null;
            }

            Assert.AreEqual(5, EnemyController.ActiveEnemies.Count);

            // Clear enemies, trigger game over, and confirm no new spawns happen
            for (int i = EnemyController.ActiveEnemies.Count - 1; i >= 0; i--)
            {
                Object.DestroyImmediate(EnemyController.ActiveEnemies[i].gameObject);
            }

            EnemyController.ActiveEnemies.Clear();
            gm.DamagePlayer(999);
            Assert.IsTrue(gm.IsGameOver);

            for (int i = 0; i < 5; i++)
            {
                yield return null;
            }

            Assert.AreEqual(0, EnemyController.ActiveEnemies.Count);
        }

        [UnityTest]
        public IEnumerator PlayerAnimatorView_TransitionsBetweenWalkDashAndAttackStates()
        {
            CreateGameManager();
            var fakeInput = new FakePlayerInput();
            PlayerController player = CreatePlayer(fakeInput);

            yield return null;
            Assert.IsNotNull(player.AnimatorView);
            Assert.AreEqual(PlayerAnimState.Idle, player.AnimatorView.CurrentState);

            fakeInput.Move = Vector2.right;
            yield return null;
            Assert.AreEqual(PlayerAnimState.Walk, player.AnimatorView.CurrentState);

            fakeInput.DashPressed = true;
            yield return null;
            fakeInput.DashPressed = false;
            Assert.AreEqual(PlayerAnimState.Dash, player.AnimatorView.CurrentState);

            player.TryTriggerStylishFinisher(false);
            yield return null;
            Assert.AreEqual(PlayerAnimState.Attack, player.AnimatorView.CurrentState);
        }
    }
}
