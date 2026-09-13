using NUnit.Framework;
using TowerPop.Logic;
using UnityEngine;

namespace TowerPop.Tests
{
    public class JuiceTests
    {
        World world;
        TowerView view;
        Juice juice;

        [SetUp]
        public void SetUp()
        {
            Tween.KillAll();
            world = WorldBuilder.Build(null);
            var board = new Board(new Feeder(9u), 6, 9u);
            board.FillEmpty();
            board.Stabilize();
            view = WorldBuilder.AttachTower(world, board, 6f);
            juice = new Juice(world, view);
        }

        [TearDown]
        public void TearDown()
        {
            Tween.KillAll();
            Object.DestroyImmediate(world.Root.gameObject);
        }

        [Test]
        public void PoolPiecesExpire()
        {
            var pool = new FxPool(world.Root, ProcMesh.Box(Vector3.one), Mats.Solid(Color.white), 8);
            for (int i = 0; i < 12; i++)
                pool.Spawn(Vector3.zero, Vector3.up, Vector3.zero, Color.red, 0.5f, Vector3.one * 0.1f);
            Assert.AreEqual(8, pool.AliveCount);
            for (int i = 0; i < 30; i++) pool.Tick(0.02f, 9.8f, 0.5f);
            Assert.AreEqual(0, pool.AliveCount);
        }

        [Test]
        public void HitstopSlowsTimeBriefly()
        {
            juice.Hitstop(0.05f);
            juice.Tick(0.02f);
            Assert.AreEqual(0.05f, juice.TimeScale, 1e-4f);
            juice.Tick(0.05f);
            Assert.AreEqual(1f, juice.TimeScale, 1e-4f);
        }

        [Test]
        public void ShakeReturnsCameraToRest()
        {
            Vector3 rest = world.Camera.transform.position;
            juice.Shake(0.5f);
            juice.Tick(0.016f);
            Assert.Greater((world.Camera.transform.position - rest).magnitude, 0f);
            for (int i = 0; i < 120; i++) juice.Tick(0.016f);
            Assert.AreEqual(0f, (world.Camera.transform.position - rest).magnitude, 1e-4f);
        }

        [Test]
        public void CollapseDetachesVisibleBlocksAndTheyLandOnFloor()
        {
            juice.Collapse();
            Assert.IsTrue(juice.Collapsing);
            for (int i = 0; i < 150; i++) juice.Tick(0.02f);
            int stillOnTower = 0;
            foreach (var b in view.GetComponentsInChildren<BlockView>(false))
                if (b.Visible) stillOnTower++;
            Assert.AreEqual(0, stillOnTower);
            int debris = 0;
            foreach (var b in world.Root.GetComponentsInChildren<BlockView>(false))
            {
                // Sandıktaki gizli satırlar kulede kalır ve zeminin altındadır.
                if (b.transform.IsChildOf(view.transform)) continue;
                Assert.GreaterOrEqual(b.transform.position.y, -0.05f);
                debris++;
            }
            Assert.Greater(debris, 0);
        }
    }
}
