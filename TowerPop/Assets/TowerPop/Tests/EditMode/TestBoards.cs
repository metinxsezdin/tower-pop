using System.Collections.Generic;
using TowerPop.Logic;

namespace TowerPop.Tests
{
    /// Verilen renkleri sırayla döndürür; bitince her çağrıda benzersiz renk verir
    /// (benzersiz renk hiçbir şeyle eşleşmez, testlere kazara zincir sokmaz).
    public sealed class ScriptedSource : IColorSource
    {
        readonly Queue<int> queue;
        int unique = 1000;

        public ScriptedSource(params int[] colors) { queue = new Queue<int>(colors); }

        public int NextColor(Board board, int col, int row)
        {
            if (queue.Count > 0) return queue.Dequeue();
            return unique++;
        }
    }

    public static class TestBoards
    {
        /// '.' hücresinin rengi: hücreye özgü, asla eşleşmez.
        public static int Filler(int col, int row) { return 10 + row * Board.Cols + col; }

        /// Satırlar tepeden (satır 0). R B Y G P = 0..4, '.' = benzersiz dolgu,
        /// küçük harf = aynı renkte Blade, '#' = Bomb. Verilmeyen satırlar dolgu.
        public static Board Make(int playable, IColorSource source, params string[] rows)
        {
            var board = new Board(source, playable, 1u);
            board.AutoShuffle = false;
            for (int r = 0; r < Board.Rows; r++)
                for (int c = 0; c < Board.Cols; c++)
                {
                    char ch = r < rows.Length ? rows[r][c] : '.';
                    board.Set(c, r, Parse(ch, c, r));
                }
            return board;
        }

        public static Board Make(int playable, params string[] rows)
        {
            return Make(playable, new ScriptedSource(), rows);
        }

        static Cell Parse(char ch, int c, int r)
        {
            switch (ch)
            {
                case 'R': return Cell.Of(0);
                case 'B': return Cell.Of(1);
                case 'Y': return Cell.Of(2);
                case 'G': return Cell.Of(3);
                case 'P': return Cell.Of(4);
                case 'r': return new Cell(0, Special.Blade);
                case 'b': return new Cell(1, Special.Blade);
                case 'y': return new Cell(2, Special.Blade);
                case 'g': return new Cell(3, Special.Blade);
                case 'p': return new Cell(4, Special.Blade);
                case '#': return new Cell(Cell.Colorless, Special.Bomb);
                default: return Cell.Of(Filler(c, r));
            }
        }

        public static int Count(Board board, EventKind kind)
        {
            int n = 0;
            foreach (var e in board.Events) if (e.Kind == kind) n++;
            return n;
        }
    }
}
