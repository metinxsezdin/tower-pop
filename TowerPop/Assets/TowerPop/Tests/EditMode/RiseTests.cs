using NUnit.Framework;
using TowerPop.Logic;

namespace TowerPop.Tests
{
    public class RiseTests
    {
        static Rise NoAdapt()
        {
            return new Rise(new RiseConfig { AdaptRate = 0f });
        }

        [Test]
        public void StartsAtConfiguredHeight()
        {
            var rise = NoAdapt();
            Assert.AreEqual(6f, rise.H, 1e-4f);
            Assert.AreEqual(6, rise.PlayableRows);
            Assert.AreEqual(2f / 6f, rise.Danger, 1e-4f);
        }

        [Test]
        public void RisesAboutOneRingInFirstFourSeconds()
        {
            var rise = NoAdapt();
            for (int i = 0; i < 40; i++) rise.Tick(0.1f);
            Assert.AreEqual(7f, rise.H, 0.05f);
        }

        [Test]
        public void SecondsPerRingRampsOverFortyFiveSeconds()
        {
            var rise = NoAdapt();
            Assert.AreEqual(4f, rise.SecondsPerRing(0f), 1e-4f);
            Assert.AreEqual(2.5f, rise.SecondsPerRing(45f), 1e-4f);
            Assert.AreEqual(2.5f, rise.SecondsPerRing(90f), 1e-4f);
        }

        [Test]
        public void PushBackUsesPerUnitAndRespectsFloor()
        {
            var rise = NoAdapt();
            rise.PushBack(5);
            Assert.AreEqual(5f, rise.H, 1e-4f);
            rise.PushBack(100);
            Assert.AreEqual(4f, rise.H, 1e-4f);
        }

        [Test]
        public void ReachingCeilingLosesAndStopsTime()
        {
            var rise = NoAdapt();
            for (int i = 0; i < 600 && !rise.Lost; i++) rise.Tick(0.1f);
            Assert.IsTrue(rise.Lost);
            Assert.AreEqual(10f, rise.H, 1e-4f);
            float t = rise.Elapsed;
            rise.Tick(1f);
            Assert.AreEqual(t, rise.Elapsed, 1e-4f);
        }

        [Test]
        public void PausedDoesNotRise()
        {
            var rise = NoAdapt();
            rise.Paused = true;
            rise.Tick(3f);
            Assert.AreEqual(6f, rise.H, 1e-4f);
            Assert.AreEqual(0f, rise.Elapsed, 1e-4f);
        }

        [Test]
        public void AdaptSlowsAboveTargetAndSpeedsBelow()
        {
            var above = new Rise(new RiseConfig());
            above.SetHeight(9.5f);
            above.Tick(1f);
            Assert.Less(above.Adapt, 1f);

            var below = new Rise(new RiseConfig());
            below.SetHeight(4f);
            below.Tick(1f);
            Assert.Greater(below.Adapt, 1f);
        }

        [Test]
        public void AdaptIsClamped()
        {
            var rise = new Rise(new RiseConfig { AdaptRate = 100f });
            rise.SetHeight(9f);
            rise.Tick(0.1f);
            Assert.AreEqual(0.6f, rise.Adapt, 1e-4f);
        }

        [Test]
        public void TargetCurveReachesPeakAtFortySeconds()
        {
            var rise = NoAdapt();
            Assert.AreEqual(6f, rise.TargetH(0f), 1e-4f);
            Assert.AreEqual(9f, rise.TargetH(40f), 1e-4f);
            Assert.AreEqual(9f, rise.TargetH(50f), 1e-4f);
        }
    }
}
