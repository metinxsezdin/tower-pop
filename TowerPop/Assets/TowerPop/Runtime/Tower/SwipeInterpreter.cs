using UnityEngine;

namespace TowerPop
{
    /// Tek parmak: blokta başlarsa en fazla bir swap, kule dışında başlarsa
    /// yatay sürükleme dönmedir. Unity girdisinden bağımsız — test edilebilir.
    public sealed class SwipeInterpreter
    {
        public float MinSwipePx = 24f;
        public float MinCos = 0.7f;

        public bool Active { get; private set; }
        public bool OnBlock { get; private set; }
        public int Col { get; private set; }
        public int Row { get; private set; }

        readonly Vector2[] dirs = new Vector2[4];
        Vector2 start;
        Vector2 last;
        bool consumed;

        public void Begin(Vector2 pos, bool onBlock, int col, int row, Vector2[] neighborDirs)
        {
            Active = true;
            OnBlock = onBlock;
            Col = col;
            Row = row;
            start = pos;
            last = pos;
            consumed = false;
            for (int i = 0; i < dirs.Length; i++) dirs[i] = i < neighborDirs.Length ? neighborDirs[i] : Vector2.zero;
        }

        public int Move(Vector2 pos, out float rotateDx)
        {
            rotateDx = 0f;
            if (!Active) return -1;
            if (!OnBlock)
            {
                rotateDx = pos.x - last.x;
                last = pos;
                return -1;
            }
            if (consumed) return -1;
            int n = Gesture.BestNeighbor(pos - start, dirs, MinSwipePx, MinCos);
            if (n >= 0) consumed = true;
            return n;
        }

        public void End()
        {
            Active = false;
        }
    }
}
