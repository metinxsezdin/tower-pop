using System.Collections.Generic;
using NUnit.Framework;
using TowerPop.Logic;

namespace TowerPop.Tests
{
    public class AdFlowTests
    {
        static void Run(AdFlow flow, float seconds, bool lost)
        {
            for (float t = 0f; t < seconds; t += 0.05f) flow.Tick(0.05f, lost);
        }

        [Test]
        public void TutorialWaitsForFirstMove()
        {
            var flow = new AdFlow();
            flow.Start();
            Run(flow, 5f, false);
            Assert.AreEqual(AdState.Tutorial, flow.State);
            Assert.AreEqual(AdRules.RoundSeconds, flow.RoundLeft, 1e-3f);
            flow.OnFirstMove();
            Assert.AreEqual(AdState.Playing, flow.State);
        }

        [Test]
        public void SurvivingTheRoundWinsThenShowsEndCard()
        {
            var flow = new AdFlow();
            var seen = new List<AdState>();
            flow.Changed += s => seen.Add(s);
            flow.Start();
            flow.OnFirstMove();
            Run(flow, 45.1f, false);
            Assert.AreEqual(AdState.Won, flow.State);
            Assert.IsTrue(flow.Won);
            Run(flow, AdFlow.OutroSeconds + 0.1f, false);
            Assert.AreEqual(AdState.EndCard, flow.State);
            CollectionAssert.AreEqual(new[] { AdState.Tutorial, AdState.Playing, AdState.Won, AdState.EndCard }, seen);
        }

        [Test]
        public void EarlyLossOffersShortenedRetry()
        {
            var flow = new AdFlow();
            flow.Start();
            flow.OnFirstMove();
            Run(flow, 20f, false);
            flow.Tick(0.05f, true);
            Assert.AreEqual(AdState.Lost, flow.State);
            Run(flow, AdFlow.OutroSeconds + 0.1f, false);
            Assert.AreEqual(AdState.RetryPrompt, flow.State);

            float elapsed = flow.AdElapsed;
            flow.AcceptRetry();
            Assert.AreEqual(AdState.Playing, flow.State);
            Assert.IsTrue(flow.RetryUsed);
            Assert.AreEqual(AdRules.RetryRoundSeconds(elapsed), flow.RoundLeft, 1e-3f);
        }

        [Test]
        public void LateLossGoesStraightToEndCard()
        {
            var flow = new AdFlow();
            flow.Start();
            flow.OnFirstMove();
            Run(flow, 42f, false);
            flow.Tick(0.05f, true);
            Run(flow, AdFlow.OutroSeconds + 0.1f, false);
            Assert.AreEqual(AdState.EndCard, flow.State);
            Assert.IsFalse(flow.Won);
        }

        [Test]
        public void SecondLossEndsEvenWithTimeLeft()
        {
            var flow = new AdFlow();
            flow.Start();
            flow.OnFirstMove();
            flow.Tick(0.05f, true);
            Run(flow, AdFlow.OutroSeconds + 0.1f, false);
            flow.AcceptRetry();
            flow.Tick(0.05f, true);
            Run(flow, AdFlow.OutroSeconds + 0.1f, false);
            Assert.AreEqual(AdState.EndCard, flow.State);
        }

        [Test]
        public void HardCapForcesEndCardFromAnyState()
        {
            var flow = new AdFlow();
            flow.Start();
            Run(flow, AdRules.HardCapSeconds + 0.1f, false);
            Assert.AreEqual(AdState.EndCard, flow.State);
        }
    }
}
