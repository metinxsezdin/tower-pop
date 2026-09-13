using System.Collections.Generic;

namespace TowerPop.Logic
{
    public sealed partial class Board
    {
        public bool AutoShuffle = true;

        readonly List<int> shufflePool = new List<int>(Cols * Rows);

        public bool FindMove(out int c1, out int r1, out int c2, out int r2)
        {
            for (int r = 0; r < PlayableRows; r++)
                for (int c = 0; c < Cols; c++)
                {
                    c1 = c; r1 = r;
                    if (Get(c, r).Special == Special.Bomb)
                    {
                        c2 = Wrap(c + 1); r2 = r;
                        return true;
                    }
                    if (SwapMatches(c, r, c + 1, r)) { c2 = Wrap(c + 1); r2 = r; return true; }
                    if (r + 1 < PlayableRows && SwapMatches(c, r, c, r + 1)) { c2 = c; r2 = r + 1; return true; }
                }
            c1 = r1 = c2 = r2 = -1;
            return false;
        }

        public bool HasMove()
        {
            int a, b, c, d;
            return FindMove(out a, out b, out c, out d);
        }

        public MoveResult Stabilize()
        {
            Events.Clear();
            var result = Resolve(-1, -1, 0);
            result.Accepted = true;
            EnsureMove();
            return result;
        }

        bool SwapMatches(int c1, int r1, int c2, int r2)
        {
            SwapCells(c1, r1, c2, r2);
            bool match = FindRuns().Count > 0;
            SwapCells(c1, r1, c2, r2);
            return match;
        }

        void EnsureMove()
        {
            if (!AutoShuffle || HasMove()) return;
            Shuffle();
        }

        /// Görünüm tahtayı okumaz: karışımın sonucu hücre hücre olayda taşınır.
        void EmitShuffled()
        {
            for (int r = 0; r < PlayableRows; r++)
                for (int c = 0; c < Cols; c++)
                {
                    var cell = Get(c, r);
                    Emit(EventKind.Shuffled, c, r, c, r, cell.Color, 0, cell.Special);
                }
        }

        void Shuffle()
        {
            shufflePool.Clear();
            for (int r = 0; r < PlayableRows; r++)
                for (int c = 0; c < Cols; c++)
                    if (Get(c, r).Special == Special.None) shufflePool.Add(Index(c, r));

            for (int attempt = 0; attempt < 100; attempt++)
            {
                for (int i = shufflePool.Count - 1; i > 0; i--)
                {
                    int j = rng.Range(i + 1);
                    int a = shufflePool[i], b = shufflePool[j];
                    var t = cells[a]; cells[a] = cells[b]; cells[b] = t;
                }
                if (FindRuns().Count == 0 && HasMove())
                {
                    EmitShuffled();
                    return;
                }
            }

            // Garantili desen: (c + 2r) % 5 hiçbir yerde ikili bile kurmaz;
            // satır 0'da 0 0 2 0 yapıp (2,0)<->(3,0) hamlesini açıyoruz.
            for (int r = 0; r < PlayableRows; r++)
                for (int c = 0; c < Cols; c++)
                    Set(c, r, Cell.Of((c + 2 * r) % ColorCount));
            Set(1, 0, Cell.Of(0));
            Set(3, 0, Cell.Of(0));
            EmitShuffled();
        }
    }
}
