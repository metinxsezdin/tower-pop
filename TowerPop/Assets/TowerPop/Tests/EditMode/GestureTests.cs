using NUnit.Framework;
using UnityEngine;

namespace TowerPop.Tests
{
    public class GestureTests
    {
        static readonly Vector2[] Dirs = { new Vector2(1, 0), new Vector2(-1, 0), new Vector2(0, 1), new Vector2(0, -1) };

        [Test]
        public void ClearSwipePicksMatchingNeighbor()
        {
            Assert.AreEqual(0, Gesture.BestNeighbor(new Vector2(60, 5), Dirs, 20f, 0.8f));
            Assert.AreEqual(3, Gesture.BestNeighbor(new Vector2(-4, -80), Dirs, 20f, 0.8f));
        }

        [Test]
        public void ShortOrDiagonalSwipeIsIgnored()
        {
            Assert.AreEqual(-1, Gesture.BestNeighbor(new Vector2(10, 0), Dirs, 20f, 0.8f));
            Assert.AreEqual(-1, Gesture.BestNeighbor(new Vector2(50, 50), Dirs, 20f, 0.8f));
        }

        [Test]
        public void YawSnapsToNearestColumn()
        {
            Assert.AreEqual(45f, Gesture.SnapYaw(67f), 1e-4f);
            Assert.AreEqual(90f, Gesture.SnapYaw(68f), 1e-4f);
            Assert.AreEqual(-45f, Gesture.SnapYaw(-30f), 1e-4f);
        }

        [Test]
        public void TouchOnNonPlayableRowIsIgnoredNotRotation()
        {
            Assert.AreEqual(Gesture.TouchStart.Block, Gesture.ClassifyStart(true, 5, 6));
            Assert.AreEqual(Gesture.TouchStart.Ignore, Gesture.ClassifyStart(true, 6, 6), "soluk önizleme satırı");
            Assert.AreEqual(Gesture.TouchStart.Ignore, Gesture.ClassifyStart(true, 11, 6), "gizli satır");
            Assert.AreEqual(Gesture.TouchStart.Rotate, Gesture.ClassifyStart(false, -1, 6));
        }

        [Test]
        public void InterpreterEmitsOneSwapPerTouch()
        {
            var s = new SwipeInterpreter { MinSwipePx = 20f, MinCos = 0.7f };
            float dx;
            s.Begin(new Vector2(100, 100), true, 3, 2, Dirs);
            Assert.AreEqual(-1, s.Move(new Vector2(110, 100), out dx));
            Assert.AreEqual(0, s.Move(new Vector2(150, 102), out dx));
            Assert.AreEqual(-1, s.Move(new Vector2(250, 102), out dx));
            Assert.AreEqual(0f, dx, 1e-4f);
            s.End();
            Assert.IsFalse(s.Active);
        }

        [Test]
        public void InterpreterOffTowerReportsIncrementalRotation()
        {
            var s = new SwipeInterpreter { MinSwipePx = 20f, MinCos = 0.7f };
            float dx;
            s.Begin(new Vector2(10, 500), false, -1, -1, Dirs);
            Assert.AreEqual(-1, s.Move(new Vector2(40, 500), out dx));
            Assert.AreEqual(30f, dx, 1e-4f);
            s.Move(new Vector2(35, 520), out dx);
            Assert.AreEqual(-5f, dx, 1e-4f);
        }
    }
}
