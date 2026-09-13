using NUnit.Framework;
using TowerPop.Logic;

namespace TowerPop.Tests
{
    public class AdRulesTests
    {
        [Test]
        public void RetryNeedsFifteenSecondRoundAfterOutroAndUnusedRetry()
        {
            // 55 − 2.2 (outro) − 15 = 37.8
            Assert.IsTrue(AdRules.CanRetry(37.7f, false));
            Assert.IsFalse(AdRules.CanRetry(37.9f, false));
            Assert.IsFalse(AdRules.CanRetry(10f, true));
        }

        [Test]
        public void RetryRoundLeavesRoomForOutroBeforeHardCap()
        {
            Assert.AreEqual(45f, AdRules.RetryRoundSeconds(5f), 1e-4f);
            Assert.AreEqual(32.8f, AdRules.RetryRoundSeconds(20f), 1e-4f);
            Assert.AreEqual(AdRules.OutroSeconds, AdFlow.OutroSeconds, 1e-6f);
        }

        [Test]
        public void HardCapAtFiftyFiveSeconds()
        {
            Assert.IsFalse(AdRules.HardCapReached(54.9f));
            Assert.IsTrue(AdRules.HardCapReached(55f));
        }
    }
}
