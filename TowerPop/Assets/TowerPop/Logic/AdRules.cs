using System;

namespace TowerPop.Logic
{
    /// Süreler reklamın başından (tutorial dahil) sayılır.
    public static class AdRules
    {
        public const float RoundSeconds = 45f;
        public const float HardCapSeconds = 55f;
        public const float MinRetrySeconds = 15f;

        public static bool CanRetry(float adElapsed, bool retryUsed)
        {
            return !retryUsed && HardCapSeconds - adElapsed >= MinRetrySeconds;
        }

        public static float RetryRoundSeconds(float adElapsed)
        {
            return Math.Min(RoundSeconds, HardCapSeconds - adElapsed);
        }

        public static bool HardCapReached(float adElapsed)
        {
            return adElapsed >= HardCapSeconds;
        }
    }
}
