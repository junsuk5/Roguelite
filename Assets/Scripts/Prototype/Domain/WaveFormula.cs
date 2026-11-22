using System;

namespace Roguelite.Prototype.Domain
{
    public static class WaveFormula
    {
        public static float ComputeSpawnInterval(float baseInterval, float minInterval, float elapsedSeconds)
        {
            float safeElapsed = Math.Max(0f, elapsedSeconds);
            return Math.Max(minInterval, baseInterval - safeElapsed * 0.008f);
        }

        public static float ComputeChargerChance(float elapsedSeconds)
        {
            float safeElapsed = Math.Max(0f, elapsedSeconds);
            float chance = 0.12f + safeElapsed * 0.004f;
            return Math.Min(1f, Math.Max(0f, chance));
        }

        public static float ComputeDifficultyScale(float elapsedSeconds)
        {
            float safeElapsed = Math.Max(0f, elapsedSeconds);
            return 1f + safeElapsed * 0.015f;
        }

        public static int ComputeBatchCount(float elapsedSeconds)
        {
            return elapsedSeconds > 45f ? 2 : 1;
        }
    }
}
