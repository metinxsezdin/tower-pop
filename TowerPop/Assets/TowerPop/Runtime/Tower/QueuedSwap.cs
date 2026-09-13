using TowerPop.Logic;

namespace TowerPop
{
    /// Hücreler hareketin başında seçilir ama swap oynatma bitince gönderilir. O arada hücreye
    /// başka bir blok geldiyse (kayma, patlama, havuzdan yeniden kullanım) swap düşürülür.
    public static class QueuedSwap
    {
        public static bool IsStillValid(TowerView view, int c1, int r1, BlockView b1, int gen1, int c2, int r2, BlockView b2, int gen2)
        {
            return Same(view, c1, r1, b1, gen1) && Same(view, c2, r2, b2, gen2);
        }

        static bool Same(TowerView view, int col, int row, BlockView expected, int generation)
        {
            if (expected == null || row < 0 || row >= Board.Rows) return false;
            var current = view.At(col, row);
            return current == expected && current.Generation == generation;
        }
    }
}
