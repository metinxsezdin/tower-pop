using System;

namespace TowerPop.Logic
{
    /// Süreler reklamın başından (tutorial dahil) sayılır. Zafer/yenilgi outrosu
    /// 55 sn sınırının içine sığmalı: tur süresi outro payını baştan düşer.
    public static class AdRules
    {
        public const float RoundSeconds = 45f;
        public const float HardCapSeconds = 55f;
        public const float MinRetrySeconds = 15f;
        public const float OutroSeconds = 2.2f;

        public static bool CanRetry(float adElapsed, bool retryUsed)
        {
            return !retryUsed && RetryRoundSeconds(adElapsed) >= MinRetrySeconds;
        }

        public static float RetryRoundSeconds(float adElapsed)
        {
            return Math.Min(RoundSeconds, HardCapSeconds - adElapsed - OutroSeconds);
        }

        public static bool HardCapReached(float adElapsed)
        {
            return adElapsed >= HardCapSeconds;
        }
    }
}
