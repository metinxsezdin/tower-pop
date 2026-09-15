using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace TowerPop.Tests
{
    public class WedgeRoundnessTests
    {
        // Tepeden bakınca kule yuvarlak görünmeli: dış yüz yay boyunca yeterince sık örneklenmeli.
        // Düz bir kiriş sekizgen silüet verir (45°'lik sütunda dış yarıçapta ~9 cm içe çökme).
        const float MaxOuterAngleGapDegrees = 6f;

        [Test]
        public void OuterFaceFollowsTheCylinderArc()
        {
            var mesh = WedgeMesh.Build(0);
            var angles = new List<float>();
            foreach (var v in mesh.vertices)
            {
                float radius = new Vector2(v.x, v.z).magnitude;
                if (radius < TowerGeometry.OuterRadius - 1e-3f) continue;
                angles.Add(Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg);
            }
            Assert.Greater(angles.Count, 1, "dış yüz köşesi bulunamadı");
            angles.Sort();

            float maxGap = 0f;
            for (int i = 1; i < angles.Count; i++) maxGap = Mathf.Max(maxGap, angles[i] - angles[i - 1]);
            Assert.Less(maxGap, MaxOuterAngleGapDegrees);
            Object.DestroyImmediate(mesh);
        }
    }
}
