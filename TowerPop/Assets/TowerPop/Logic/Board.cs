using System;
using System.Collections.Generic;

namespace TowerPop.Logic
{
    /// 8 × 14 silindir ızgara. Satır 0 kulenin tepesi. Yukarıdan hiçbir şey düşmez:
    /// silinen hücrenin altındakiler yukarı kayar, en dibe IColorSource renk koyar.
    public sealed partial class Board
    {
        public const int Cols = 8;
        public const int Rows = 14;
        public const int ColorCount = 5;

        readonly Cell[] cells = new Cell[Cols * Rows];
        readonly bool[] marked = new bool[Cols * Rows];
        readonly IColorSource source;
        readonly Rng rng;

        public readonly List<BoardEvent> Events = new List<BoardEvent>(256);
        public int PlayableRows { get; private set; }

        public Board(IColorSource source, int playableRows, uint seed)
        {
            this.source = source;
            rng = new Rng(seed);
            PlayableRows = Clamp(playableRows, 1, Rows - 1);
            for (int i = 0; i < cells.Length; i++) cells[i] = Cell.None;
        }

        public static int Wrap(int col)
        {
            int c = col % Cols;
            return c < 0 ? c + Cols : c;
        }

        public static bool Adjacent(int c1, int r1, int c2, int r2)
        {
            if (r1 == r2) return Wrap(c1 - c2) == 1 || Wrap(c2 - c1) == 1;
            return Wrap(c1) == Wrap(c2) && Math.Abs(r1 - r2) == 1;
        }

        static int Index(int col, int row) { return row * Cols + Wrap(col); }
        static int Clamp(int v, int lo, int hi) { return v < lo ? lo : (v > hi ? hi : v); }

        public Cell Get(int col, int row) { return cells[Index(col, row)]; }
        public void Set(int col, int row, Cell cell) { cells[Index(col, row)] = cell; }

        public void FillEmpty()
        {
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Cols; c++)
                    if (Get(c, r).IsEmpty()) Set(c, r, Cell.Of(source.NextColor(this, c, r)));
        }

        public MoveResult TrySwap(int c1, int r1, int c2, int r2)
        {
            Events.Clear();
            var result = new MoveResult();
            c1 = Wrap(c1); c2 = Wrap(c2);
            if (r1 < 0 || r2 < 0 || r1 >= PlayableRows || r2 >= PlayableRows) return result;
            if (!Adjacent(c1, r1, c2, r2)) return result;

            if (Get(c1, r1).Special == Special.Bomb || Get(c2, r2).Special == Special.Bomb)
            {
                result = FireBomb(c1, r1, c2, r2);
                result.Accepted = true;
                EnsureMove();
                return result;
            }

            SwapCells(c1, r1, c2, r2);
            if (FindRuns().Count == 0)
            {
                SwapCells(c1, r1, c2, r2);
                Emit(EventKind.Rejected, c1, r1, c2, r2, 0, 0, Special.None);
                return result;
            }

            Emit(EventKind.Swapped, c1, r1, c2, r2, 0, 0, Special.None);
            result = Resolve(Index(c1, r1), Index(c2, r2), 0);
            result.Accepted = true;
            EnsureMove();
            return result;
        }

        public MoveResult SetPlayableRows(int n)
        {
            Events.Clear();
            n = Clamp(n, 1, Rows - 1);
            var result = new MoveResult { Accepted = true };
            if (n <= PlayableRows)
            {
                PlayableRows = n;
                EnsureMove();
                return result;
            }
            for (int r = PlayableRows; r < n; r++)
                Emit(EventKind.RowEmerged, 0, r, 0, r, 0, 0, Special.None);
            PlayableRows = n;
            result = Resolve(-1, -1, 0);
            result.Accepted = true;
            EnsureMove();
            return result;
        }

        /// hintA/hintB: swap'lanan hücre indeksleri (yalnızca ilk zincir adımında
        /// geçerli, özel blok yeri seçimi için). chainStart: önceki adım sayısı.
        MoveResult Resolve(int hintA, int hintB, int chainStart)
        {
            var result = new MoveResult();
            int chain = chainStart;
            while (true)
            {
                var found = FindRuns();
                if (found.Count == 0) break;
                chain++;

                Array.Clear(marked, 0, marked.Length);
                for (int i = 0; i < found.Count; i++)
                    for (int k = 0; k < found[i].Length; k++)
                    {
                        int col, row;
                        RunCell(found[i], k, out col, out row);
                        marked[Index(col, row)] = true;
                    }

                Array.Clear(created, 0, created.Length);
                Array.Clear(fired, 0, fired.Length);
                CreateSpecials(found, hintA, hintB, chain);
                FireBlades(chain);

                int cleared = ClearMarked(chain);
                result.Cleared += cleared;
                result.PushUnits += cleared * chain;
                Collapse();
                hintA = -1; hintB = -1;
            }
            result.MaxChain = chain;
            return result;
        }

        int ClearMarked(int chain)
        {
            int n = 0;
            for (int i = 0; i < cells.Length; i++)
            {
                if (!marked[i]) continue;
                int col = i % Cols, row = i / Cols;
                Emit(EventKind.Matched, col, row, col, row, cells[i].Color, chain, cells[i].Special);
                cells[i] = Cell.None;
                n++;
            }
            return n;
        }

        void Collapse()
        {
            for (int c = 0; c < Cols; c++)
            {
                int write = 0;
                for (int read = 0; read < Rows; read++)
                {
                    var cell = cells[Index(c, read)];
                    if (cell.IsEmpty()) continue;
                    if (read != write)
                    {
                        cells[Index(c, write)] = cell;
                        Emit(EventKind.Shifted, c, read, c, write, cell.Color, 0, cell.Special);
                    }
                    write++;
                }
                for (int r = write; r < Rows; r++) cells[Index(c, r)] = Cell.None;
                for (int r = write; r < Rows; r++)
                {
                    int color = source.NextColor(this, c, r);
                    cells[Index(c, r)] = Cell.Of(color);
                    Emit(EventKind.Spawned, c, r, c, r, color, 0, Special.None);
                }
            }
        }

        void SwapCells(int c1, int r1, int c2, int r2)
        {
            int a = Index(c1, r1), b = Index(c2, r2);
            var t = cells[a]; cells[a] = cells[b]; cells[b] = t;
        }

        void Emit(EventKind kind, int col, int row, int col2, int row2, int color, int chain, Special special)
        {
            Events.Add(new BoardEvent { Kind = kind, Col = col, Row = row, Col2 = col2, Row2 = row2, Color = color, Chain = chain, Special = special });
        }
    }
}
