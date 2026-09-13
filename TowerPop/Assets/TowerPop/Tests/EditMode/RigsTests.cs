using NUnit.Framework;
using UnityEngine;

namespace TowerPop.Tests
{
    public class RigsTests
    {
        World world;

        [SetUp]
        public void SetUp()
        {
            Tween.KillAll();
            world = WorldBuilder.Build(null);
        }

        [TearDown]
        public void TearDown()
        {
            Tween.KillAll();
            Object.DestroyImmediate(world.Root.gameObject);
        }

        [Test]
        public void MoodThresholds()
        {
            Assert.AreEqual(Mood.Calm, Moods.FromDanger(0.49f));
            Assert.AreEqual(Mood.Worried, Moods.FromDanger(0.5f));
            Assert.AreEqual(Mood.Worried, Moods.FromDanger(0.79f));
            Assert.AreEqual(Mood.Panic, Moods.FromDanger(0.8f));
        }

        [Test]
        public void RobotStandsOnTowerTopAndPanicShowsExclaim()
        {
            var rig = new RobotRig(world.Robot);
            float top = TowerGeometry.TopLocalY(7f);
            rig.Tick(0.016f, top, 0.1f);
            Assert.AreEqual(top, world.Robot.transform.localPosition.y, 0.03f);
            Assert.IsFalse(world.Robot.transform.Find("fx_exclaim").gameObject.activeSelf);

            rig.Tick(0.016f, top, 0.95f);
            Assert.AreEqual(Mood.Panic, rig.Mood);
            Assert.IsTrue(world.Robot.transform.Find("fx_exclaim").gameObject.activeSelf);
            Assert.Greater(Mathf.Abs(Mathf.DeltaAngle(0f, world.Robot.Part("arm_l").localEulerAngles.z)), 100f);
        }

        [Test]
        public void SwayGrowsWithDanger()
        {
            var calm = new SwayRig(world.Wobble);
            float calmMax = 0f, dangerMax = 0f;
            for (int i = 0; i < 200; i++)
            {
                calm.Tick(0.02f, 0f);
                calmMax = Mathf.Max(calmMax, Quaternion.Angle(Quaternion.identity, world.Wobble.localRotation));
            }
            var danger = new SwayRig(world.Wobble);
            for (int i = 0; i < 200; i++)
            {
                danger.Tick(0.02f, 1f);
                dangerMax = Mathf.Max(dangerMax, Quaternion.Angle(Quaternion.identity, world.Wobble.localRotation));
            }
            Assert.Less(calmMax, 1f);
            Assert.Greater(dangerMax, 2.5f);
            Assert.Less(dangerMax, 5f);
        }

        [Test]
        public void ChestClosesOverDuration()
        {
            var chest = new ChestRig(world.Chest);
            var lid = world.Chest.Part("lid");
            chest.Open();
            // Euler x > 90 geri okunurken (70,180,180)'e döner: açıyı quaternion'la karşılaştır.
            Assert.Less(Quaternion.Angle(Quaternion.Euler(110f, 0f, 0f), lid.localRotation), 0.5f);
            chest.Close(0.5f);
            for (int i = 0; i < 30; i++) Tween.Step(0.02f);
            Assert.Less(Quaternion.Angle(Quaternion.identity, lid.localRotation), 0.5f);
        }
    }
}
