namespace TowerPop.Logic
{
    public enum Special { None = 0, Blade = 1, Bomb = 2 }

    public struct Cell
    {
        public const int Empty = -2;
        public const int Colorless = -1;

        public int Color;
        public Special Special;

        public Cell(int color, Special special) { Color = color; Special = special; }

        public static Cell Of(int color) { return new Cell(color, Special.None); }
        public static Cell None { get { return new Cell(Empty, Special.None); } }

        // Property değil metot: Playworks TRACE'i 'I' ile başlayan getter'larda bozuk JS üretiyor.
        public bool IsEmpty() { return Color == Empty; }
        public bool Matchable { get { return Color >= 0; } }
    }
}
