using NUnit.Framework;
using TowerPop.Logic;
using UnityEngine;

namespace TowerPop.Tests
{
    public class WedgeMeshTests
    {
        [Test]
        public void VerticesStayInsideTheRingSegment()
        {
            var mesh = WedgeMesh.Build(0);
            Assert.AreEqual(216, mesh.vertexCount);
            foreach (var v in mesh.vertices)
            {
                float radius = new Vector2(v.x, v.z).magnitude;
                Assert.GreaterOrEqual(radius, TowerGeometry.InnerRadius - 1e-3f);
                Assert.LessOrEqual(radius, TowerGeometry.OuterRadius + 1e-3f);
                Assert.LessOrEqual(Mathf.Abs(v.y), TowerGeometry.RingHeight * 0.5f);
                float angle = Mathf.Abs(Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg);
                Assert.Less(angle, TowerGeometry.ColumnDegrees * 0.5f);
            }
        }

        [Test]
        public void NormalsAreUnitAndTrianglesFaceOutward()
        {
            var mesh = WedgeMesh.Build(0);
            var v = mesh.vertices;
            var n = mesh.normals;
            var t = mesh.triangles;
            foreach (var normal in n) Assert.AreEqual(1f, normal.magnitude, 1e-3f);
            for (int i = 0; i < t.Length; i += 3)
            {
                Vector3 cross = Vector3.Cross(v[t[i + 1]] - v[t[i]], v[t[i + 2]] - v[t[i]]);
                if (cross.sqrMagnitude < 1e-12f) continue;
                Vector3 avg = n[t[i]] + n[t[i + 1]] + n[t[i + 2]];
                Assert.Greater(Vector3.Dot(cross, avg), 0f, "üçgen " + i / 3);
            }
        }

        [Test]
        public void OuterFaceUsesItsAtlasCellAndHasTangents()
        {
            var mesh = WedgeMesh.Build(3);
            Assert.AreEqual(mesh.vertexCount, mesh.tangents.Length);
            float flatU = (WedgeMesh.FlatCell + 0.5f) / WedgeMesh.AtlasCells;
            int outer = 0;
            foreach (var uv in mesh.uv)
            {
                if (Mathf.Abs(uv.x - flatU) < 1e-5f) continue;
                Assert.GreaterOrEqual(uv.x, 3f / 8f - 1e-4f);
                Assert.LessOrEqual(uv.x, 4f / 8f + 1e-4f);
                outer++;
            }
            // Dış yüz (+w) ızgarası 6 × 6 vertex.
            Assert.AreEqual(36, outer);
        }

        [Test]
        public void SymbolCellMapping()
        {
            Assert.AreEqual(2, WedgeMesh.SymbolCell(2, Special.None));
            Assert.AreEqual(WedgeMesh.BladeCell, WedgeMesh.SymbolCell(2, Special.Blade));
            Assert.AreEqual(WedgeMesh.BombCell, WedgeMesh.SymbolCell(Cell.Colorless, Special.Bomb));
            Assert.AreEqual(WedgeMesh.FlatCell, WedgeMesh.SymbolCell(1234, Special.None));
        }
    }
}
