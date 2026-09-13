using NUnit.Framework;
using TowerPop.Logic;

namespace TowerPop.Tests
{
    public class AdRulesTests
    {
        [Test]
        public void RetryNeedsFifteenSecondsLeftAndUnusedRetry()
        {
            Assert.IsTrue(AdRules.CanRetry(40f, false));
            Assert.IsFalse(AdRules.CanRetry(40.1f, false));
            Assert.IsFalse(AdRules.CanRetry(10f, true));
        }

        [Test]
        public void RetryRoundIsShortenedToRemainingTime()
        {
            Assert.AreEqual(45f, AdRules.RetryRoundSeconds(5f), 1e-4f);
            Assert.AreEqual(35f, AdRules.RetryRoundSeconds(20f), 1e-4f);
        }

        [Test]
        public void HardCapAtFiftyFiveSeconds()
        {
            Assert.IsFalse(AdRules.HardCapReached(54.9f));
            Assert.IsTrue(AdRules.HardCapReached(55f));
        }
    }
}
