using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace TowerPop
{
    /// "Kuleyi döndürebilirsin" ipucu: ui_rotate_ring çiziminin 3D hâli. Birbirini kovalayan iki kalın ok,
    /// sandık ağzının üstünde kuleyi sarar. Derinlikle çizildiği için arka yarıyı kule kapatır;
    /// öndeki ok başı sola, arkadaki (gizli) ok başı sağa bakar. Beyaz üst yüz, açık mavi yan yüz, kahve kenar.
    /// Wobble'a bağlıdır (kuleyle yalpalar) ama kule transform'una değil: kule dönünce halka dönmez.
    public sealed class RotateRing
    {
        const float Radius = TowerGeometry.OuterRadius + 0.4f;
        const float Lift = 0.8f;
        const float BodyWidth = 0.26f;
        const float HeadWidth = 0.52f;
        const float HeadLength = 0.44f;
        const float Thickness = 0.14f;
        const float OutlineWidth = 0.06f;
        /// Ön ve arkadaki boşluk (radyan): bir okun ucu diğerinin kuyruğuna bakar.
        const float Gap = 0.24f;
        const float SegmentsPerRadian = 22f;

        static readonly Color Face = new Color(0.97f, 0.98f, 1f);
        static readonly Color Side = new Color(0.62f, 0.8f, 0.97f);
        static readonly Color Glow = new Color(0.5f, 0.72f, 0.95f);
        static readonly Color Outline = new Color32(0x5A, 0x33, 0x36, 0xFF);

        sealed class Builder
        {
            public readonly List<Vector3> Verts = new List<Vector3>(512);
            public readonly List<Vector3> Normals = new List<Vector3>(512);
            public readonly List<int> Tris = new List<int>(1536);

            public int Add(Vector3 p, Vector3 n)
            {
                Verts.Add(p);
                Normals.Add(n);
                return Verts.Count - 1;
            }

            public void Tri(int a, int b, int c) { Tris.Add(a); Tris.Add(b); Tris.Add(c); }

            public Mesh Build(string name)
            {
                var mesh = new Mesh { name = name };
                mesh.vertices = Verts.ToArray();
                mesh.normals = Normals.ToArray();
                mesh.triangles = Tris.ToArray();
                mesh.RecalculateBounds();
                return mesh;
            }
        }

        readonly Transform root;
        float time;

        public bool Visible { get { return root.gameObject.activeSelf; } }

        public RotateRing(Transform wobble)
        {
            root = Placeholders.Node(wobble, "rotate_ring", new Vector3(0f, Lift, 0f), Vector3.zero);

            var top = new Builder();
            var side = new Builder();
            var outline = new Builder();
            // θ artışı = yukarıdan saat yönü; θ=π kameraya en yakın nokta.
            AddArrow(top, side, outline, Mathf.PI + Gap * 0.5f, Mathf.PI * 2f - Gap * 0.5f); // önden sola, arkaya
            AddArrow(top, side, outline, Gap * 0.5f, Mathf.PI - Gap * 0.5f);                  // arkadan sağa, öne

            Renderer(Placeholders.Part(root, "outline", outline.Build("RotateRingOutline"), Mats.Solid(Outline, 0.3f), Vector3.zero, Vector3.one, Vector3.zero));
            Renderer(Placeholders.Part(root, "side", side.Build("RotateRingSide"), Mats.Emissive(Side, Glow * 0.3f), Vector3.zero, Vector3.one, Vector3.zero));
            Renderer(Placeholders.Part(root, "top", top.Build("RotateRingTop"), Mats.Emissive(Face, Glow * 0.25f), Vector3.zero, Vector3.one, Vector3.zero));
            root.gameObject.SetActive(false);
        }

        public void Show()
        {
            time = 0f;
            root.gameObject.SetActive(true);
        }

        public void Hide()
        {
            root.gameObject.SetActive(false);
        }

        public void Tick(float dt)
        {
            if (!Visible) return;
            time += dt;
            float pulse = 1f + Mathf.Sin(time * 4f) * 0.03f;
            root.localScale = new Vector3(pulse, 1f, pulse);
            // Ok yönünde hafif ileri-geri itiş.
            root.localRotation = Quaternion.Euler(0f, Mathf.Sin(time * 2.6f) * 9f, 0f);
        }

        static void Renderer(Transform t)
        {
            var r = t.GetComponent<MeshRenderer>();
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
        }

        /// Kuyruk start'ta, uç tip'te; gövde sabit genişlik, baş HeadWidth'ten sıfıra daralır.
        static void AddArrow(Builder top, Builder side, Builder outline, float start, float tip)
        {
            float headAngle = HeadLength / Radius;
            float headBase = tip - headAngle;
            float yTop = Thickness * 0.5f, yBottom = -Thickness * 0.5f;
            float outlineAngle = OutlineWidth / Radius;

            AddTop(top, start, headBase, BodyWidth, BodyWidth, yTop);
            AddTop(top, headBase, tip, HeadWidth, 0f, yTop);
            AddWalls(side, start, headBase, BodyWidth, BodyWidth, yTop, yBottom, 0f);
            AddWalls(side, headBase, tip, HeadWidth, 0f, yTop, yBottom, 0f);
            AddCap(side, start, BodyWidth, yTop, yBottom, 0f);
            AddCap(side, headBase, HeadWidth, yTop, yBottom, 0f);

            // Kahve kenar: üst yüzün hemen altında daha geniş bir dudak + yan yüzlerin altında ince şerit.
            float lipY = yTop - 0.008f;
            float stripTop = yBottom + 0.035f, stripBottom = yBottom - 0.012f;
            AddTop(outline, start - outlineAngle, headBase, BodyWidth + OutlineWidth, BodyWidth + OutlineWidth, lipY);
            AddTop(outline, headBase - outlineAngle * 0.5f, tip + outlineAngle * 1.8f, HeadWidth + OutlineWidth * 2f, 0f, lipY);
            AddWalls(outline, start - outlineAngle * 0.3f, headBase, BodyWidth, BodyWidth, stripTop, stripBottom, 0.006f);
            AddWalls(outline, headBase, tip, HeadWidth, 0f, stripTop, stripBottom, 0.006f);
            AddCap(outline, start - 0.006f / Radius, BodyWidth + 0.012f, yTop, yBottom - 0.012f, 0f);
            AddCap(outline, headBase - 0.006f / Radius, HeadWidth + 0.012f, stripTop, stripBottom, 0f);
        }

        static int Steps(float a0, float a1)
        {
            return Mathf.Max(1, Mathf.CeilToInt(Mathf.Abs(a1 - a0) * SegmentsPerRadian));
        }

        static Vector3 Dir(float a) { return new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)); }

        /// Yukarı bakan yüz; genişlik w0'dan w1'e doğrusal değişir.
        static void AddTop(Builder b, float a0, float a1, float w0, float w1, float y)
        {
            int n = Steps(a0, a1);
            int prevIn = -1, prevOut = -1;
            for (int k = 0; k <= n; k++)
            {
                float t = (float)k / n, a = Mathf.Lerp(a0, a1, t), half = Mathf.Lerp(w0, w1, t) * 0.5f;
                var d = Dir(a);
                int vin = b.Add(d * (Radius - half) + Vector3.up * y, Vector3.up);
                int vout = b.Add(d * (Radius + half) + Vector3.up * y, Vector3.up);
                if (k > 0)
                {
                    b.Tri(prevIn, prevOut, vout);
                    b.Tri(prevIn, vout, vin);
                }
                prevIn = vin; prevOut = vout;
            }
        }

        /// Dış ve iç yan yüzler; extra yarım genişliğe eklenir (kenar şeridini duvarın biraz dışına çıkarmak için).
        static void AddWalls(Builder b, float a0, float a1, float w0, float w1, float yTop, float yBottom, float extra)
        {
            int n = Steps(a0, a1);
            int pOutTop = -1, pOutBot = -1, pInTop = -1, pInBot = -1;
            for (int k = 0; k <= n; k++)
            {
                float t = (float)k / n, a = Mathf.Lerp(a0, a1, t), half = Mathf.Lerp(w0, w1, t) * 0.5f + extra;
                var d = Dir(a);
                int outTop = b.Add(d * (Radius + half) + Vector3.up * yTop, d);
                int outBot = b.Add(d * (Radius + half) + Vector3.up * yBottom, d);
                int inTop = b.Add(d * (Radius - half) + Vector3.up * yTop, -d);
                int inBot = b.Add(d * (Radius - half) + Vector3.up * yBottom, -d);
                if (k > 0)
                {
                    b.Tri(pOutBot, outTop, pOutTop);
                    b.Tri(pOutBot, outBot, outTop);
                    b.Tri(pInBot, pInTop, inTop);
                    b.Tri(pInBot, inTop, inBot);
                }
                pOutTop = outTop; pOutBot = outBot; pInTop = inTop; pInBot = inBot;
            }
        }

        /// a açısında, akışın tersine (-teğet) bakan dikdörtgen kapak.
        static void AddCap(Builder b, float a, float w, float yTop, float yBottom, float extra)
        {
            var d = Dir(a);
            var n = -new Vector3(Mathf.Cos(a), 0f, -Mathf.Sin(a));
            float half = w * 0.5f + extra;
            int outTop = b.Add(d * (Radius + half) + Vector3.up * yTop, n);
            int inTop = b.Add(d * (Radius - half) + Vector3.up * yTop, n);
            int inBot = b.Add(d * (Radius - half) + Vector3.up * yBottom, n);
            int outBot = b.Add(d * (Radius + half) + Vector3.up * yBottom, n);
            b.Tri(outTop, inTop, inBot);
            b.Tri(outTop, inBot, outBot);
        }
    }
}
