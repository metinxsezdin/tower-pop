using System.Collections.Generic;

namespace TowerPop.Logic
{
    public struct Run
    {
        public int Start;
        public int Length;
        public bool Horizontal;
        public int Line;
    }

    public sealed partial class Board
    {
        readonly List<Run> runs = new List<Run>(16);

        /// Oynanabilir satırlardaki 3+ hatlar. Dönen liste yeniden kullanılır.
        public List<Run> FindRuns()
        {
            runs.Clear();
            for (int r = 0; r < PlayableRows; r++) HorizontalRuns(r);
            for (int c = 0; c < Cols; c++) VerticalRuns(c);
            return runs;
        }

        public static void RunCell(Run run, int i, out int col, out int row)
        {
            if (run.Horizontal) { col = Wrap(run.Start + i); row = run.Line; }
            else { col = run.Line; row = run.Start + i; }
        }

        void HorizontalRuns(int row)
        {
            int first = Get(0, row).Color;
            bool ring = first >= 0;
            for (int c = 1; c < Cols && ring; c++)
                if (Get(c, row).Color != first) ring = false;
            if (ring)
            {
                runs.Add(new Run { Start = 0, Length = Cols, Horizontal = true, Line = row });
                return;
            }

            // Bir hattın ortasından başlamamak için rengin değiştiği sütundan başla.
            int start = 0;
            for (int c = 0; c < Cols; c++)
                if (Get(c, row).Color != Get(c - 1, row).Color) { start = c; break; }

            int i = 0;
            while (i < Cols)
            {
                int color = Get(start + i, row).Color;
                int len = 1;
                while (i + len < Cols && Get(start + i + len, row).Color == color) len++;
                if (color >= 0 && len >= 3)
                    runs.Add(new Run { Start = Wrap(start + i), Length = len, Horizontal = true, Line = row });
                i += len;
            }
        }

        void VerticalRuns(int col)
        {
            int r = 0;
            while (r < PlayableRows)
            {
                int color = Get(col, r).Color;
                int len = 1;
                while (r + len < PlayableRows && Get(col, r + len).Color == color) len++;
                if (color >= 0 && len >= 3)
                    runs.Add(new Run { Start = r, Length = len, Horizontal = false, Line = col });
                r += len;
            }
        }
    }
}
