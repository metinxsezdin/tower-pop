using NUnit.Framework;
using TowerPop.Logic;
using UnityEngine;

namespace TowerPop.Tests
{
    public class WorldTests
    {
        World world;

        [SetUp]
        public void SetUp() { world = WorldBuilder.Build(null); }

        [TearDown]
        public void TearDown() { Object.DestroyImmediate(world.Root.gameObject); }

        [Test]
        public void ModelSlotsExposeContractParts()
        {
            foreach (var part in new[] { "body", "head", "visor", "eye_l", "eye_r", "antenna", "arm_l", "arm_r", "foot_l", "foot_r" })
                Assert.IsNotNull(world.Robot.Part(part), "robot." + part);
            Assert.IsNotNull(world.Chest.Part("lid"));
            Assert.IsNotNull(world.Lamp.Part("shade"));
            Assert.IsNotNull(world.Lamp.Part("bulb"));
        }

        [Test]
        public void LampBottomTouchesRobotAtCeilingHeight()
        {
            var bulb = world.Lamp.Part("bulb").GetComponent<Renderer>();
            Assert.AreEqual(WorldBuilder.LampBottomY, bulb.bounds.min.y, 0.05f);
            float robotTopAtCeiling = WorldBuilder.MouthY + TowerGeometry.TopLocalY(WorldBuilder.CeilingH) + Placeholders.RobotHeight;
            Assert.AreEqual(WorldBuilder.LampBottomY, robotTopAtCeiling, 0.05f);
        }

        [Test]
        public void ChestLeavesRoomForTower()
        {
            foreach (var r in world.Chest.GetComponentsInChildren<Renderer>())
            {
                if (r.transform.IsChildOf(world.Chest.Part("lid"))) continue;
                var b = r.bounds;
                bool overlapsTowerFootprint = b.min.x < TowerGeometry.OuterRadius && b.max.x > -TowerGeometry.OuterRadius
                    && b.min.z < TowerGeometry.OuterRadius && b.max.z > -TowerGeometry.OuterRadius
                    && b.max.y > 0.13f;
                Assert.IsFalse(overlapsTowerFootprint, r.name);
            }
        }

        [Test]
        public void AttachTowerPlacesTopAtHeight()
        {
            var board = new Board(new Feeder(5u), 6, 5u);
            board.FillEmpty();
            var view = WorldBuilder.AttachTower(world, board, 6f);
            Assert.AreEqual(WorldBuilder.MouthY + 6f * TowerGeometry.RingHeight, view.transform.position.y, 1e-3f);
        }
    }
}
