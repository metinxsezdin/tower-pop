using System;
using System.Collections.Generic;

namespace TowerPop.Logic
{
    public sealed partial class Board
    {
        const int AllColors = -99;

        readonly bool[] created = new bool[Cols * Rows];
        readonly bool[] fired = new bool[Cols * Rows];

        void CreateSpecials(List<Run> found, int hintA, int hintB, int chain)
        {
            for (int i = 0; i < found.Count; i++)
            {
                var run = found[i];
                Special kind = run.Length >= 5 ? Special.Bomb : (run.Length == 4 ? Special.Blade : Special.None);
                if (kind == Special.None) continue;

                int pick = -1;
                for (int k = 0; k < run.Length && pick < 0; k++)
                {
                    int idx = RunIndex(run, k);
                    if ((idx == hintA || idx == hintB) && CanBecomeSpecial(idx)) pick = idx;
                }
                if (pick < 0 && CanBecomeSpecial(RunIndex(run, run.Length / 2))) pick = RunIndex(run, run.Length / 2);
                for (int k = 0; k < run.Length && pick < 0; k++)
                    if (CanBecomeSpecial(RunIndex(run, k))) pick = RunIndex(run, k);
                if (pick < 0) continue;

                int color = kind == Special.Bomb ? Cell.Colorless : cells[pick].Color;
                marked[pick] = false;
                created[pick] = true;
                cells[pick] = new Cell(color, kind);
                Emit(EventKind.SpecialCreated, pick % Cols, pick / Cols, pick % Cols, pick / Cols, color, chain, kind);
            }
        }

        bool CanBecomeSpecial(int idx)
        {
            return marked[idx] && !created[idx] && cells[idx].Special == Special.None;
        }

        static int RunIndex(Run run, int k)
        {
            int col, row;
            RunCell(run, k, out col, out row);
            return Index(col, row);
        }

        void FireBlades(int chain)
        {
            bool again = true;
            while (again)
            {
                again = false;
                for (int i = 0; i < cells.Length; i++)
                {
                    if (!marked[i] || fired[i] || cells[i].Special != Special.Blade) continue;
                    fired[i] = true;
                    again = true;
                    int row = i / Cols;
                    Emit(EventKind.SpecialFired, i % Cols, row, i % Cols, row, cells[i].Color, chain, Special.Blade);
                    for (int c = 0; c < Cols; c++)
                    {
                        int j = Index(c, row);
                        if (!created[j]) marked[j] = true;
                    }
                }
            }
        }

        MoveResult FireBomb(int c1, int r1, int c2, int r2)
        {
            bool firstIsBomb = Get(c1, r1).Special == Special.Bomb;
            int bc = firstIsBomb ? c1 : c2, br = firstIsBomb ? r1 : r2;
            int oc = firstIsBomb ? c2 : c1, orow = firstIsBomb ? r2 : r1;
            var other = Get(oc, orow);
            int target = other.Special == Special.Bomb ? AllColors : other.Color;

            Array.Clear(marked, 0, marked.Length);
            Array.Clear(created, 0, created.Length);
            Array.Clear(fired, 0, fired.Length);
            Emit(EventKind.SpecialFired, bc, br, oc, orow, target, 1, Special.Bomb);

            marked[Index(bc, br)] = true;
            for (int r = 0; r < PlayableRows; r++)
                for (int c = 0; c < Cols; c++)
                {
                    var cell = Get(c, r);
                    if (target == AllColors || (cell.Matchable && cell.Color == target)) marked[Index(c, r)] = true;
                }
            FireBlades(1);

            int cleared = ClearMarked(1);
            Collapse();
            var rest = Resolve(-1, -1, 1);
            var result = new MoveResult();
            result.Cleared = cleared + rest.Cleared;
            result.PushUnits = cleared + rest.PushUnits;
            result.MaxChain = Math.Max(1, rest.MaxChain);
            return result;
        }
    }
}
