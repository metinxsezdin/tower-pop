namespace TowerPop.Logic
{
    /// Yeni blok rengi: yerleştiği anda 3'lü hat kurmayan rastgele renk.
    /// Dolum ve dip dolumunda en fazla 4 renk yasaklanır, 5 renk olduğu için
    /// her zaman uygun renk vardır.
    public sealed class Feeder : IColorSource
    {
        readonly Rng rng;

        public Feeder(uint seed) { rng = new Rng(seed); }

        public int NextColor(Board board, int col, int row)
        {
            int first = rng.Range(Board.ColorCount);
            for (int k = 0; k < Board.ColorCount; k++)
            {
                int color = (first + k) % Board.ColorCount;
                if (!MakesLine(board, col, row, color)) return color;
            }
            return first;
        }

        public static bool MakesLine(Board board, int col, int row, int color)
        {
            int left = 0;
            while (left < Board.Cols - 1 && board.Get(col - 1 - left, row).Color == color) left++;
            int right = 0;
            while (right < Board.Cols - 1 - left && board.Get(col + 1 + right, row).Color == color) right++;
            if (left + right + 1 >= 3) return true;

            int up = 0;
            while (up < 2 && row - 1 - up >= 0 && board.Get(col, row - 1 - up).Color == color) up++;
            int down = 0;
            while (down < 2 && row + 1 + down < Board.Rows && board.Get(col, row + 1 + down).Color == color) down++;
            return up + down + 1 >= 3;
        }
    }
}
