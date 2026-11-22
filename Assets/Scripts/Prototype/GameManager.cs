using System;
using System.Collections.Generic;
using Roguelite.Prototype.Domain;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Roguelite.Prototype
{
    public sealed class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        private ProgressionModel _progression = new ProgressionModel();

        public int MaxHp => _progression.MaxHp;
        public int CurrentHp => _progression.CurrentHp;
        public int Level => _progression.Level;
        public int CurrentExp => _progression.CurrentExp;
        public int ExpToNextLevel => _progression.ExpToNextLevel;
        public int KillCount => _progression.KillCount;
        public float ElapsedTime { get; private set; }

        public bool IsGameOver => _progression.IsGameOver;
        public bool IsLevelUpPaused { get; private set; }

        public event Action<List<UpgradeOption>> OnLevelUpOffered;
        public event Action OnGameOver;

        private float _hitstopTimer;

        private void Awake()
        {
            Instance = this;
            _progression = new ProgressionModel();
            Time.timeScale = 1f;
            Time.fixedDeltaTime = 1f / 60f;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }

            Time.timeScale = 1f;
        }

        private void Update()
        {
            if (_hitstopTimer > 0f)
            {
                _hitstopTimer -= Time.unscaledDeltaTime;
                if (_hitstopTimer <= 0f && !IsLevelUpPaused && !IsGameOver)
                {
                    Time.timeScale = 1f;
                }
            }

            if (!IsGameOver && !IsLevelUpPaused)
            {
                ElapsedTime += Time.deltaTime;
            }
        }

        public void TriggerHitstop(float duration)
        {
            if (IsGameOver || IsLevelUpPaused)
            {
                return;
            }

            _hitstopTimer = Mathf.Max(_hitstopTimer, duration);
            Time.timeScale = 0.08f;
        }

        public void NotifyEnemyKilled()
        {
            _progression.RegisterKill();
        }

        public void AddExperience(int amount)
        {
            if (IsGameOver || IsLevelUpPaused)
            {
                return;
            }

            if (_progression.AddExperience(amount))
            {
                OpenLevelUpChoices();
            }
        }

        private void OpenLevelUpChoices()
        {
            IsLevelUpPaused = true;
            _hitstopTimer = 0f;
            Time.timeScale = 0f;

            List<UpgradeOption> options = UpgradeSystem.RollChoices(3);
            OnLevelUpOffered?.Invoke(options);
        }

        public void SelectUpgrade(UpgradeOption option)
        {
            PlayerController player = PlayerController.Instance;
            if (player != null)
            {
                switch (option.Type)
                {
                    case UpgradeType.AttackSpeed:
                        player.UpgradeFireRate(0.78f);
                        break;
                    case UpgradeType.ExtraProjectile:
                        player.AddProjectileCount(1);
                        break;
                    case UpgradeType.DashCooldown:
                        player.UpgradeDashCooldown(0.75f);
                        break;
                    case UpgradeType.StylishFinisherPower:
                        player.UpgradeFinisherPower(14, 0.35f);
                        break;
                    case UpgradeType.MoveSpeed:
                        player.UpgradeMoveSpeed(0.75f);
                        break;
                    case UpgradeType.MaxHpHeal:
                        _progression.IncreaseMaxHpAndHeal(20, 35);
                        break;
                }
            }

            IsLevelUpPaused = false;
            Time.timeScale = 1f;
        }

        public void DamagePlayer(int amount)
        {
            if (_progression.ApplyDamage(amount))
            {
                _hitstopTimer = 0f;
                Time.timeScale = 0f;
                OnGameOver?.Invoke();
            }
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;
            EnemyController.ActiveEnemies.Clear();
            Scene active = SceneManager.GetActiveScene();
            SceneManager.LoadScene(active.buildIndex);
        }
    }
}
