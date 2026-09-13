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

        static void RunUntil(AdFlow flow, AdState target, float maxSeconds)
        {
            for (float t = 0f; t < maxSeconds && flow.State != target; t += 0.05f) flow.Tick(0.05f, false);
        }

        sealed class Recorder
        {
            public readonly List<AdState> Seen = new List<AdState>();
            public float WonAt = -1f;
            public float EndAt = -1f;

            public Recorder(AdFlow flow)
            {
                flow.Changed += s =>
                {
                    Seen.Add(s);
                    if (s == AdState.Won) WonAt = flow.AdElapsed;
                    if (s == AdState.EndCard) EndAt = flow.AdElapsed;
                };
            }

            public void AssertWinOutroFitsCap(AdFlow flow)
            {
                Assert.AreEqual(AdState.EndCard, flow.State);
                Assert.IsTrue(flow.Won, "zafer end card'ı değil");
                CollectionAssert.Contains(Seen, AdState.Won);
                Assert.AreEqual(AdState.Won, Seen[Seen.Count - 2], "end card zafer outrosundan gelmeli");
                Assert.LessOrEqual(WonAt + AdFlow.OutroSeconds, AdRules.HardCapSeconds + 0.06f);
                Assert.GreaterOrEqual(EndAt - WonAt, AdFlow.OutroSeconds - 0.06f, "outro kırpıldı");
            }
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
        public void SurvivingRetryWinsWithOutroBeforeHardCap()
        {
            var flow = new AdFlow();
            var rec = new Recorder(flow);
            flow.Start();
            flow.OnFirstMove();
            Run(flow, 20f, false);
            flow.Tick(0.05f, true);
            Run(flow, AdFlow.OutroSeconds + 0.1f, false);
            Assert.AreEqual(AdState.RetryPrompt, flow.State);
            flow.AcceptRetry();
            RunUntil(flow, AdState.EndCard, 40f);
            rec.AssertWinOutroFitsCap(flow);
        }

        [Test]
        public void IdleTutorialShortensRoundSoWinOutroFitsHardCap()
        {
            var flow = new AdFlow();
            var rec = new Recorder(flow);
            flow.Start();
            Run(flow, 12f, false);
            flow.OnFirstMove();
            Assert.AreEqual(AdRules.HardCapSeconds - flow.AdElapsed - AdFlow.OutroSeconds, flow.RoundLeft, 1e-3f);
            RunUntil(flow, AdState.EndCard, 50f);
            rec.AssertWinOutroFitsCap(flow);
        }

        [Test]
        public void HardCapWhilePlayingWithoutLossCountsAsWin()
        {
            var flow = new AdFlow();
            flow.Start();
            flow.OnFirstMove();
            flow.Tick(AdRules.HardCapSeconds + 1f, false);
            Assert.AreEqual(AdState.EndCard, flow.State);
            Assert.IsTrue(flow.Won);
        }

        [Test]
        public void HardCapOnLossTickIsNotAWin()
        {
            var flow = new AdFlow();
            flow.Start();
            flow.OnFirstMove();
            flow.Tick(AdRules.HardCapSeconds + 1f, true);
            Assert.AreEqual(AdState.EndCard, flow.State);
            Assert.IsFalse(flow.Won);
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
        public void RetryPromptExpiresToEndCardWhenRetryWindowCloses()
        {
            var flow = new AdFlow();
            flow.Start();
            flow.OnFirstMove();
            Run(flow, 30f, false);
            flow.Tick(0.05f, true);
            Run(flow, AdFlow.OutroSeconds + 0.1f, false);
            Assert.AreEqual(AdState.RetryPrompt, flow.State);

            // ~40 sn: 55 − 40 − 2.2 < 15 → tekrar penceresi kapandı.
            Run(flow, 8f, false);
            Assert.AreEqual(AdState.EndCard, flow.State);
            Assert.IsFalse(flow.Won);

            flow.AcceptRetry();
            Assert.AreEqual(AdState.EndCard, flow.State);
            Assert.IsFalse(flow.RetryUsed);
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
            Assert.IsFalse(flow.Won);
        }
    }
}
