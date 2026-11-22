using System;

namespace Roguelite.Prototype.Domain
{
    public sealed class ProgressionModel
    {
        public int MaxHp { get; private set; }
        public int CurrentHp { get; private set; }
        public int Level { get; private set; }
        public int CurrentExp { get; private set; }
        public int ExpToNextLevel { get; private set; }
        public int KillCount { get; private set; }
        public bool IsGameOver { get; private set; }

        public ProgressionModel(int initialMaxHp = 100, int initialExpToNextLevel = 40)
        {
            MaxHp = Math.Max(1, initialMaxHp);
            CurrentHp = MaxHp;
            Level = 1;
            CurrentExp = 0;
            ExpToNextLevel = Math.Max(1, initialExpToNextLevel);
            KillCount = 0;
            IsGameOver = false;
        }

        public void RegisterKill()
        {
            KillCount++;
        }

        public bool AddExperience(int amount)
        {
            if (IsGameOver || amount <= 0)
            {
                return false;
            }

            CurrentExp += amount;
            if (CurrentExp >= ExpToNextLevel)
            {
                CurrentExp -= ExpToNextLevel;
                Level++;
                ExpToNextLevel = (int)Math.Round(ExpToNextLevel * 1.38f + 15f, MidpointRounding.AwayFromZero);
                return true;
            }

            return false;
        }

        public bool ApplyDamage(int amount)
        {
            if (IsGameOver || amount <= 0)
            {
                return false;
            }

            CurrentHp = Math.Max(0, CurrentHp - amount);
            if (CurrentHp <= 0)
            {
                IsGameOver = true;
                return true;
            }

            return false;
        }

        public void IncreaseMaxHpAndHeal(int maxHpBonus, int healAmount)
        {
            if (IsGameOver)
            {
                return;
            }

            MaxHp += Math.Max(0, maxHpBonus);
            CurrentHp = Math.Min(MaxHp, CurrentHp + Math.Max(0, healAmount));
        }
    }
}
