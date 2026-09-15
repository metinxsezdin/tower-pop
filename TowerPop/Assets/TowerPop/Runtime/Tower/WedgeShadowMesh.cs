using UnityEngine;

namespace TowerPop
{
    /// Blokların altına düşen prosedürel yumuşak temas gölgesi (contact shadow).
    /// WebGL / Playworks ortamında real-time shadow map olmasa dahi blokların
    /// birbirinin üzerine gölge düşürmesini ve 3D derinlik kazanmasını sağlar.
    public static class WedgeShadowMesh
    {
        static Mesh shadowMesh;

        public static Mesh Get()
        {
            if (shadowMesh == null) shadowMesh = Build();
            return shadowMesh;
        }

        public static Mesh Build()
        {
            const int segmentsAngle = 8;
            const int segmentsRadial = 6;

            float mid = TowerGeometry.MidRadius;
            const float gapDegrees = 1.0f;
            const float gapY = 0.035f;

            float halfAngle = (TowerGeometry.ColumnDegrees - gapDegrees) * 0.5f * Mathf.Deg2Rad;
            float halfH = (TowerGeometry.RingHeight - gapY) * 0.5f;
            float halfZ = (TowerGeometry.OuterRadius - TowerGeometry.InnerRadius) * 0.5f;

            // Gölgeyi altındaki bloğun üst yüzeyinin tam üzerine yerleştiriyoruz (-RingHeight + halfH)
            float shadowY = -TowerGeometry.RingHeight + halfH + 0.003f;

            // Yumuşak kenarlar için açıyı ve yarıçapı hafif genişletiyoruz
            const float angleMargin = 0.035f;
            const float zMarginInner = 0.05f;
            const float zMarginOuter = 0.08f;

            int vertCount = (segmentsAngle + 1) * (segmentsRadial + 1);
            var verts = new Vector3[vertCount];
            var colors = new Color32[vertCount];
            var uvs = new Vector2[vertCount];
            var tris = new int[segmentsAngle * segmentsRadial * 6];

            int vIdx = 0;
            for (int i = 0; i <= segmentsAngle; i++)
            {
                float u = (float)i / segmentsAngle;
                float theta = Mathf.Lerp(-halfAngle - angleMargin, halfAngle + angleMargin, u);

                for (int j = 0; j <= segmentsRadial; j++)
                {
                    float v = (float)j / segmentsRadial;
                    float localZ = Mathf.Lerp(-halfZ - zMarginInner, halfZ + zMarginOuter, v);

                    // Işık açısına uygun olarak gölgeyi hafifçe sola ve öne kaydırıyoruz
                    Vector3 q = new Vector3(0f, shadowY, localZ);
                    float rho = mid + q.z;
                    Vector3 pos = new Vector3(Mathf.Sin(theta) * rho - 0.015f, shadowY, Mathf.Cos(theta) * rho - 0.015f);

                    verts[vIdx] = pos;
                    uvs[vIdx] = new Vector2(u, v);

                    // Kenarlarda yumuşak saydamlaşma (Feathered Edge)
                    float edgeU = Mathf.Min(u, 1f - u) * 2f;
                    float edgeV = Mathf.Min(v, 1f - v) * 2f;
                    float factor = Mathf.SmoothStep(0f, 1f, edgeU) * Mathf.SmoothStep(0f, 1f, edgeV);

                    byte alpha = (byte)(165f * factor);
                    colors[vIdx] = new Color32(0, 0, 0, alpha);

                    vIdx++;
                }
            }

            int tIdx = 0;
            for (int i = 0; i < segmentsAngle; i++)
            {
                for (int j = 0; j < segmentsRadial; j++)
                {
                    int row1 = i * (segmentsRadial + 1);
                    int row2 = (i + 1) * (segmentsRadial + 1);

                    tris[tIdx++] = row1 + j;
                    tris[tIdx++] = row2 + j;
                    tris[tIdx++] = row2 + j + 1;

                    tris[tIdx++] = row1 + j;
                    tris[tIdx++] = row2 + j + 1;
                    tris[tIdx++] = row1 + j + 1;
                }
            }

            var mesh = new Mesh { name = "wedge_shadow" };
            mesh.vertices = verts;
            mesh.colors32 = colors;
            mesh.uv = uvs;
            mesh.triangles = tris;
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
