using System.Collections.Generic;
using UnityEngine;

namespace TowerPop
{
    public sealed class MeshBuilder
    {
        public readonly List<Vector3> V = new List<Vector3>(256);
        public readonly List<Vector3> N = new List<Vector3>(256);
        public readonly List<Vector2> UV = new List<Vector2>(256);
        public readonly List<int> T = new List<int>(512);

        /// Unity'de ön yüz: cross(b-a, c-a) dışarı bakar. Sıra ters verilirse düzeltilir.
        public void Tri(Vector3 a, Vector3 b, Vector3 c, Vector3 na, Vector3 nb, Vector3 nc, Vector3 outward)
        {
            if (Vector3.Dot(Vector3.Cross(b - a, c - a), outward) < 0f)
            {
                var tv = b; b = c; c = tv;
                var tn = nb; nb = nc; nc = tn;
            }
            int o = V.Count;
            V.Add(a); V.Add(b); V.Add(c);
            N.Add(na); N.Add(nb); N.Add(nc);
            T.Add(o); T.Add(o + 1); T.Add(o + 2);
        }

        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 outward)
        {
            Tri(a, b, c, outward, outward, outward, outward);
            Tri(a, c, d, outward, outward, outward, outward);
        }

        public Mesh Build(string name)
        {
            var m = new Mesh { name = name };
            m.SetVertices(V);
            m.SetNormals(N);
            if (UV.Count == V.Count) m.SetUVs(0, UV);
            m.SetTriangles(T, 0);
            m.RecalculateBounds();
            return m;
        }
    }

    public static class ProcMesh
    {
        public static Mesh Box(Vector3 size)
        {
            var b = new MeshBuilder();
            Vector3 h = size * 0.5f;
            Vector3[] dirs = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
            for (int f = 0; f < 6; f++)
            {
                Vector3 d = dirs[f];
                Vector3 u = Mathf.Abs(d.y) > 0.5f ? Vector3.right : Vector3.up;
                Vector3 w = Vector3.Cross(d, u);
                Vector3 center = Vector3.Scale(d, h);
                Vector3 su = Vector3.Scale(u, h), sw = Vector3.Scale(w, h);
                b.Quad(center - su - sw, center + su - sw, center + su + sw, center - su + sw, d);
            }
            return b.Build("box");
        }

        public static Mesh Frustum(float rBottom, float rTop, float height, int segments)
        {
            var b = new MeshBuilder();
            float slope = (rBottom - rTop) / height;
            for (int i = 0; i < segments; i++)
            {
                float a0 = i * Mathf.PI * 2f / segments, a1 = (i + 1) * Mathf.PI * 2f / segments;
                Vector3 d0 = new Vector3(Mathf.Sin(a0), 0f, Mathf.Cos(a0));
                Vector3 d1 = new Vector3(Mathf.Sin(a1), 0f, Mathf.Cos(a1));
                Vector3 n0 = (d0 + Vector3.up * slope).normalized;
                Vector3 n1 = (d1 + Vector3.up * slope).normalized;
                Vector3 p0 = d0 * rBottom, p1 = d1 * rBottom;
                Vector3 q0 = d0 * rTop + Vector3.up * height, q1 = d1 * rTop + Vector3.up * height;
                Vector3 mid = ((d0 + d1) * 0.5f).normalized;
                b.Tri(p0, p1, q1, n0, n1, n1, mid);
                b.Tri(p0, q1, q0, n0, n1, n0, mid);
                if (rTop > 0f) b.Tri(Vector3.up * height, q0, q1, Vector3.up, Vector3.up, Vector3.up, Vector3.up);
                if (rBottom > 0f) b.Tri(Vector3.zero, p1, p0, Vector3.down, Vector3.down, Vector3.down, Vector3.down);
            }
            return b.Build("frustum");
        }

        public static Mesh Cylinder(float r, float h, int segments)
        {
            return Frustum(r, r, h, segments);
        }

        public static Mesh Sphere(float r, int lon, int lat)
        {
            var b = new MeshBuilder();
            for (int j = 0; j < lat; j++)
            {
                float t0 = Mathf.PI * j / lat, t1 = Mathf.PI * (j + 1) / lat;
                for (int i = 0; i < lon; i++)
                {
                    float p0 = Mathf.PI * 2f * i / lon, p1 = Mathf.PI * 2f * (i + 1) / lon;
                    Vector3 a = Dir(t0, p0), bb = Dir(t0, p1), c = Dir(t1, p1), d = Dir(t1, p0);
                    Vector3 mid = (a + bb + c + d).normalized;
                    if (j > 0) b.Tri(a * r, bb * r, c * r, a, bb, c, mid);
                    if (j < lat - 1) b.Tri(a * r, c * r, d * r, a, c, d, mid);
                }
            }
            return b.Build("sphere");
        }

        static Vector3 Dir(float theta, float phi)
        {
            return new Vector3(Mathf.Sin(theta) * Mathf.Sin(phi), Mathf.Cos(theta), Mathf.Sin(theta) * Mathf.Cos(phi));
        }
    }
}
