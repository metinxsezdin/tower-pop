using UnityEngine;

namespace TowerPop
{
    /// Konsept görselden örneklenmiş renkler (lineer uzayda Color32 sRGB olarak girilir).
    public static class Palette
    {
        public static readonly Color[] Blocks =
        {
            new Color32(0xE8, 0x3B, 0x3B, 0xFF), // kırmızı
            new Color32(0x2F, 0x7C, 0xF2, 0xFF), // mavi
            new Color32(0xFF, 0xC4, 0x24, 0xFF), // sarı
            new Color32(0x3B, 0xB5, 0x48, 0xFF), // yeşil
            new Color32(0xA2, 0x52, 0xE3, 0xFF), // mor
        };

        public static readonly Color BombWhite = new Color32(0xF7, 0xF4, 0xEE, 0xFF);
        public static readonly Color Floor = new Color32(0xC9, 0x9A, 0x6B, 0xFF);
        public static readonly Color Wall = new Color32(0x9D, 0xB4, 0xD6, 0xFF);
        public static readonly Color WallTrim = new Color32(0xF2, 0xE9, 0xDA, 0xFF);
        public static readonly Color Chest = new Color32(0xE0, 0x8A, 0x3C, 0xFF);
        public static readonly Color ChestTrim = new Color32(0xF6, 0xD3, 0x6B, 0xFF);
        public static readonly Color RobotBody = new Color32(0xE9, 0xC9, 0xB5, 0xFF);
        public static readonly Color RobotVisor = new Color32(0x2B, 0x33, 0x55, 0xFF);
        public static readonly Color RobotEye = new Color32(0x6F, 0xE3, 0xFF, 0xFF);
        public static readonly Color UiCream = new Color32(0xF6, 0xEE, 0xE6, 0xFF);
        public static readonly Color UiBrown = new Color32(0x5A, 0x33, 0x36, 0xFF);
        public static readonly Color DangerLow = new Color32(0xFF, 0xA2, 0x1F, 0xFF);
        public static readonly Color DangerHigh = new Color32(0xF0, 0x3E, 0x32, 0xFF);
        public static readonly Color Sky = new Color32(0xC8, 0xD8, 0xEE, 0xFF);

        /// Kule bloklarının doygunluk çarpanı. UI ve oyuncaklar temel Blocks renklerini kullanır.
        const float BlockSaturation = 1.35f;
        static readonly Color[] SaturatedBlocks = SaturateAll(Blocks, BlockSaturation);

        public static Color Block(int color)
        {
            return color >= 0 && color < SaturatedBlocks.Length ? SaturatedBlocks[color] : BombWhite;
        }

        /// Rengi kendi parlaklığındaki griden uzağa iter (amount > 1 doygunluğu artırır).
        /// Unity HSV API'si yerine düz aritmetik: Playworks'te ek bağımlılık yok.
        static Color Saturate(Color c, float amount)
        {
            float gray = c.r * 0.2126f + c.g * 0.7152f + c.b * 0.0722f;
            return new Color(
                Mathf.Clamp01(gray + (c.r - gray) * amount),
                Mathf.Clamp01(gray + (c.g - gray) * amount),
                Mathf.Clamp01(gray + (c.b - gray) * amount),
                c.a);
        }

        static Color[] SaturateAll(Color[] source, float amount)
        {
            var result = new Color[source.Length];
            for (int i = 0; i < source.Length; i++) result[i] = Saturate(source[i], amount);
            return result;
        }
    }
}
