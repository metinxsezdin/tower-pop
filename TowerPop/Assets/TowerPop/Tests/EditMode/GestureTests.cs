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
    }
}
