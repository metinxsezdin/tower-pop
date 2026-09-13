using System;
using UnityEngine;

namespace TowerPop
{
    public static class UiSprites
    {
        static Sprite rounded, circle, hand, arrow;

        public static Sprite Rounded
        {
            get
            {
                if (rounded == null) rounded = Make(96, 96, 40f, (x, y) => RoundBox(x - 48f, y - 48f, 48f, 48f, 40f));
                return rounded;
            }
        }

        public static Sprite Circle
        {
            get
            {
                if (circle == null) circle = Make(64, 64, 0f, (x, y) => Mathf.Sqrt((x - 32f) * (x - 32f) + (y - 32f) * (y - 32f)) - 31f);
                return circle;
            }
        }

        /// Beyaz eldiven: avuç + yukarı bakan işaret parmağı + manşet.
        public static Sprite Hand
        {
            get
            {
                if (hand == null) hand = Make(128, 160, 0f, (x, y) =>
                    Mathf.Min(Mathf.Min(
                        Mathf.Sqrt((x - 64f) * (x - 64f) + (y - 62f) * (y - 62f)) - 40f,
                        Capsule(x, y, 64f, 72f, 64f, 138f, 16f)),
                        RoundBox(x - 64f, y - 20f, 38f, 13f, 6f)));
                return hand;
            }
        }

        /// Soldan sağa kavisli ok.
        public static Sprite Arrow
        {
            get
            {
                if (arrow == null) arrow = Make(160, 80, 0f, (x, y) =>
                {
                    float arc = Mathf.Abs(Mathf.Sqrt((x - 80f) * (x - 80f) + (y + 40f) * (y + 40f)) - 90f) - 6f;
                    if (x < 14f || x > 142f) arc = 1e3f;
                    float head = Mathf.Min(Capsule(x, y, 150f, 24f, 128f, 40f, 6f), Capsule(x, y, 150f, 24f, 132f, 4f, 6f));
                    return Mathf.Min(arc, head);
                });
                return arrow;
            }
        }

        static Sprite Make(int w, int h, float border, Func<float, float, float> sdf)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            var pixels = new Color32[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float d = sdf(x + 0.5f, y + 0.5f);
                    byte a = (byte)(Mathf.Clamp01(0.5f - d) * 255f);
                    pixels[y * w + x] = new Color32(255, 255, 255, a);
                }
            tex.SetPixels32(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(border, border, border, border));
        }

        static float RoundBox(float px, float py, float hx, float hy, float r)
        {
            float dx = Mathf.Abs(px) - (hx - r), dy = Mathf.Abs(py) - (hy - r);
            float ox = Mathf.Max(dx, 0f), oy = Mathf.Max(dy, 0f);
            return Mathf.Sqrt(ox * ox + oy * oy) + Mathf.Min(Mathf.Max(dx, dy), 0f) - r;
        }

        static float Capsule(float px, float py, float ax, float ay, float bx, float by, float r)
        {
            float pax = px - ax, pay = py - ay, bax = bx - ax, bay = by - ay;
            float t = Mathf.Clamp01((pax * bax + pay * bay) / (bax * bax + bay * bay));
            float dx = pax - bax * t, dy = pay - bay * t;
            return Mathf.Sqrt(dx * dx + dy * dy) - r;
        }
    }
}
