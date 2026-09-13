using NUnit.Framework;
using UnityEngine;

namespace TowerPop.Tests
{
    public class GeometryTests
    {
        [Test]
        public void CellCentersFollowColumnAngles()
        {
            var c0 = TowerGeometry.CellCenterLocal(0, 0);
            Assert.AreEqual(0f, c0.x, 1e-4f);
            Assert.AreEqual(TowerGeometry.MidRadius, c0.z, 1e-4f);
            Assert.AreEqual(-0.5f * TowerGeometry.RingHeight, c0.y, 1e-4f);

            var c2 = TowerGeometry.CellCenterLocal(2, 3);
            Assert.AreEqual(TowerGeometry.MidRadius, c2.x, 1e-4f);
            Assert.AreEqual(0f, c2.z, 1e-4f);
            Assert.AreEqual(-3.5f * TowerGeometry.RingHeight, c2.y, 1e-4f);
        }

        [Test]
        public void PickFromFrontHitsColumnFour()
        {
            int col, row;
            var ray = new Ray(new Vector3(0f, -0.3f, -10f), Vector3.forward);
            Assert.IsTrue(TowerGeometry.Pick(ray, out col, out row));
            Assert.AreEqual(4, col);
            Assert.AreEqual(0, row);
        }

        [Test]
        public void PickFromSideHitsColumnTwo()
        {
            int col, row;
            var ray = new Ray(new Vector3(10f, -1.2f, 0f), Vector3.left);
            Assert.IsTrue(TowerGeometry.Pick(ray, out col, out row));
            Assert.AreEqual(2, col);
            Assert.AreEqual(2, row);
        }

        [Test]
        public void PickMissesBesideAndAboveTower()
        {
            int col, row;
            Assert.IsFalse(TowerGeometry.Pick(new Ray(new Vector3(5f, -1f, -10f), Vector3.forward), out col, out row));
            Assert.IsFalse(TowerGeometry.Pick(new Ray(new Vector3(0f, 0.5f, -10f), Vector3.forward), out col, out row));
        }
    }
}
