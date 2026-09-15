using System.Collections.Generic;
using TowerPop.Logic;
using UnityEngine;

namespace TowerPop
{
    /// Pahlı kama: yerel kartezyen yuvarlatılmış kutu (u = yay, v = yükseklik,
    /// w = yarıçap) kule ekseni etrafında bükülür. Normaller analitik, dikişsiz.
    public static class WedgeMesh
    {
        public const int AtlasCells = 8;
        public const int FlatCell = 5;
        public const int BladeCell = 6;
        public const int BombCell = 7;

        const float Bevel = 0.07f;
        const float GapDegrees = 1.0f;
        const float GapY = 0.035f;
        const int BevelSteps = 2;
        /// Yay ekseninde (u) düz bölümün parça sayısı. Büküm köşe başına uygulanıyor; ara köşe
        /// olmazsa dış yüz kiriş olur ve kule tepeden sekizgen görünür.
        const int ArcSegments = 8;

        /// Dış yüzün fiziksel en/boy oranı (bükülmüş genişlik / yükseklik), atlas
        /// hücrelerini bu yüze göre sıkıştırmak için (bkz. TpArt.Generate).
        public static readonly float OuterFaceAspect =
            (TowerGeometry.ColumnDegrees - GapDegrees) * Mathf.Deg2Rad * TowerGeometry.OuterRadius /
            (TowerGeometry.RingHeight - GapY);

        static readonly Mesh[] Cache = new Mesh[AtlasCells];

        public static int SymbolCell(int color, Special special)
        {
            if (special == Special.Bomb) return BombCell;
            if (special == Special.Blade) return BladeCell;
            return color >= 0 && color < Board.ColorCount ? color : FlatCell;
        }

        public static Mesh Get(int cell)
        {
            if (Cache[cell] == null) Cache[cell] = Build(cell);
            return Cache[cell];
        }

        public static Mesh Build(int cell)
        {
            float mid = TowerGeometry.MidRadius;
            float halfAngle = (TowerGeometry.ColumnDegrees - GapDegrees) * 0.5f * Mathf.Deg2Rad;
            var e = new Vector3(halfAngle * mid, (TowerGeometry.RingHeight - GapY) * 0.5f, (TowerGeometry.OuterRadius - TowerGeometry.InnerRadius) * 0.5f);
            float r = Mathf.Min(Bevel, Mathf.Min(e.x, Mathf.Min(e.y, e.z)) * 0.9f);
            float[][] samples = { Samples(e.x, r, ArcSegments), Samples(e.y, r, 1), Samples(e.z, r, 1) };

            var verts = new List<Vector3>(216);
            var norms = new List<Vector3>(216);
            var uvs = new List<Vector2>(216);
            var tans = new List<Vector4>(216);
            var tris = new List<int>(1200);

            for (int a = 0; a < 3; a++)
                for (int s = -1; s <= 1; s += 2)
                {
                    int b = (a + 1) % 3, c = (a + 2) % 3;
                    float[] sb = samples[b], sc = samples[c];
                    int start = verts.Count;
                    for (int i = 0; i < sb.Length; i++)
                        for (int j = 0; j < sc.Length; j++)
                        {
                            var p = Vector3.zero;
                            p[a] = s * e[a]; p[b] = sb[i]; p[c] = sc[j];
                            var inner = new Vector3(
                                Mathf.Clamp(p.x, -(e.x - r), e.x - r),
                                Mathf.Clamp(p.y, -(e.y - r), e.y - r),
                                Mathf.Clamp(p.z, -(e.z - r), e.z - r));
                            Vector3 diff = p - inner;
                            Vector3 n = diff.sqrMagnitude > 1e-12f ? diff.normalized : AxisDir(a, s);
                            Vector3 q = inner + n * r;

                            float theta = q.x / mid;
                            verts.Add(Bend(q, theta, mid));
                            norms.Add(BendNormal(n, theta));
                            tans.Add(new Vector4(Mathf.Cos(theta), 0f, -Mathf.Sin(theta), 1f));
                            if (a == 2 && s > 0)
                                uvs.Add(new Vector2((cell + (q.x / e.x * 0.5f + 0.5f)) / AtlasCells, q.y / e.y * 0.5f + 0.5f));
                            else
                                uvs.Add(new Vector2((FlatCell + 0.5f) / AtlasCells, 0.5f));
                        }

                    Vector3 outward = BendNormal(AxisDir(a, s), 0f);
                    for (int i = 0; i < sb.Length - 1; i++)
                        for (int j = 0; j < sc.Length - 1; j++)
                        {
                            int i00 = start + i * sc.Length + j;
                            int i10 = start + (i + 1) * sc.Length + j;
                            int i11 = start + (i + 1) * sc.Length + j + 1;
                            int i01 = start + i * sc.Length + j + 1;
                            AddTri(tris, verts, norms, i00, i10, i11);
                            AddTri(tris, verts, norms, i00, i11, i01);
                        }
                }

            var mesh = new Mesh { name = "wedge-" + cell };
            mesh.SetVertices(verts);
            mesh.SetNormals(norms);
            mesh.SetTangents(tans);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        /// Eksen boyunca örnekler: iki uçta çeyrek daire pahı, ortası `middleSegments` parçaya bölünmüş düz bölüm.
        static float[] Samples(float half, float r, int middleSegments)
        {
            int inner = middleSegments - 1;
            var list = new float[2 * (BevelSteps + 1) + inner];
            for (int k = 0; k <= BevelSteps; k++)
            {
                float phi = k * 90f / BevelSteps * Mathf.Deg2Rad;
                list[k] = -(half - r) - r * Mathf.Cos(phi);
                list[BevelSteps + 1 + inner + k] = (half - r) + r * Mathf.Sin(phi);
            }
            for (int k = 1; k <= inner; k++)
                list[BevelSteps + k] = Mathf.Lerp(-(half - r), half - r, (float)k / middleSegments);
            return list;
        }

        static Vector3 AxisDir(int axis, int sign)
        {
            var d = Vector3.zero;
            d[axis] = sign;
            return d;
        }

        static Vector3 Bend(Vector3 q, float theta, float mid)
        {
            float rho = mid + q.z;
            return new Vector3(Mathf.Sin(theta) * rho, q.y, Mathf.Cos(theta) * rho);
        }

        static Vector3 BendNormal(Vector3 n, float theta)
        {
            var radial = new Vector3(Mathf.Sin(theta), 0f, Mathf.Cos(theta));
            var tangent = new Vector3(Mathf.Cos(theta), 0f, -Mathf.Sin(theta));
            return (tangent * n.x + Vector3.up * n.y + radial * n.z).normalized;
        }

        static void AddTri(List<int> tris, List<Vector3> v, List<Vector3> n, int a, int b, int c)
        {
            Vector3 cross = Vector3.Cross(v[b] - v[a], v[c] - v[a]);
            if (Vector3.Dot(cross, n[a] + n[b] + n[c]) < 0f) { int t = b; b = c; c = t; }
            tris.Add(a); tris.Add(b); tris.Add(c);
        }
    }
}
