using System.Collections.Generic;
using UnityEngine;

namespace TowerPop
{
    /// Resources/Hud altındaki el çizimi UI sprite'ları (TpUiImport içe aktarır; luna.json includes'ta).
    /// Dosya yoksa Hud prosedürel UiSprites yedeğine düşer.
    /// Klasör adında büyük 'I' olmamalı: Luna export'u yolları Türkçe kültürle küçültüyor ("UI" → "uı"),
    /// runtime ise "ui" arıyor ve Resources.Load bulamıyor.
    public static class UiArt
    {
        public const string Folder = "Hud";

        public const string Pill = "ui_pill";
        public const string LevelChip = "ui_level_chip";
        public const string BarFrame = "ui_bar_frame";
        public const string BarFill = "ui_bar_fill";
        public const string Banner = "ui_banner";
        public const string ButtonGreen = "ui_button_green";
        public const string ButtonOrange = "ui_button_orange";
        public const string EndCard = "ui_endcard";
        public const string Hand = "ui_hand";
        public const string Arrow = "ui_arrow";
        public const string Logo = "ui_logo";
        public const string Exclaim = "ui_exclaim";

        static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

        public static Sprite Load(string name)
        {
            Sprite sprite;
            if (cache.TryGetValue(name, out sprite) && sprite != null) return sprite;
            sprite = Resources.Load<Sprite>(Folder + "/" + name);
            cache[name] = sprite;
            return sprite;
        }
    }
}
