using System;
using System.Collections.Generic;
using TowerPop.Logic;
using UnityEngine;

namespace TowerPop
{
    /// Board'un olay listesini fazlar halinde oynatır. Mantık animasyonu beklemez;
    /// görünüm kendi ızgara kopyasını olaylarla ilerletir ve tahtayı okumaz.
    public sealed class TowerView : MonoBehaviour
    {
        public const float SwapTime = 0.14f;
        public const float RejectTime = 0.26f;
        public const float FireTime = 0.12f;
        public const float PopTime = 0.16f;
        public const float RiseTime = 0.18f;
        public const float ShuffleTime = 0.32f;
        public const float PreviewDim = 0.45f;

        enum PhaseKind { Swap, Fire, Pop, Rise, Flash, Shuffle }

        sealed class Phase
        {
            public PhaseKind Kind;
            public float Duration;
            public readonly List<BoardEvent> Events = new List<BoardEvent>(32);
        }

        public Board Board { get; private set; }
        public float Yaw { get; private set; }
        public float Height { get; private set; }
        public float MouthY { get; private set; }
        public bool Busy { get { return current != null || phases.Count > 0; } }

        public event Action<BoardEvent, Vector3> EventStarted;
        public event Action<int, int, Vector3> PopStarted;

        readonly BlockView[] grid = new BlockView[Board.Cols * Board.Rows];
        readonly Stack<BlockView> pool = new Stack<BlockView>(32);
        readonly Queue<Phase> phases = new Queue<Phase>();
        readonly List<BlockView> popping = new List<BlockView>(32);
        readonly List<BlockView> touched = new List<BlockView>(64);
        Phase current;
        float phaseTime;
        Material blockMat;

        public void Init(Board board, float mouthY)
        {
            Board = board;
            MouthY = mouthY;
            blockMat = Resources.Load<Material>("Materials/Block");
            for (int r = 0; r < Board.Rows; r++)
                for (int c = 0; c < Board.Cols; c++)
                {
                    var cell = board.Get(c, r);
                    var b = Take();
                    b.SetCell(cell.Color, cell.Special);
                    b.Place(c, r);
                    grid[Index(c, r)] = b;
                }
            SetHeight(board.PlayableRows);
        }

        static int Index(int col, int row) { return row * Board.Cols + Board.Wrap(col); }

        public BlockView At(int col, int row) { return grid[Index(col, row)]; }

        public void SetYaw(float yaw)
        {
            Yaw = yaw;
            transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
        }

        public void SetHeight(float h)
        {
            Height = h;
            var p = transform.localPosition;
            p.y = MouthY + TowerGeometry.TopLocalY(h);
            transform.localPosition = p;
            UpdateVisibility();
        }

        public Vector3 CellWorld(int col, int row)
        {
            return transform.TransformPoint(TowerGeometry.CellOuterLocal(col, row));
        }

        public void Enqueue(List<BoardEvent> events)
        {
            Phase phase = null;
            for (int i = 0; i < events.Count; i++)
            {
                var e = events[i];
                var kind = KindOf(e.Kind);
                if (phase == null || phase.Kind != kind)
                {
                    phase = new Phase { Kind = kind, Duration = DurationOf(kind, e.Kind) };
                    phases.Enqueue(phase);
                }
                phase.Events.Add(e);
            }
        }

        public void ApplyInstant(List<BoardEvent> events)
        {
            Flush();
            Enqueue(events);
            Flush();
        }

        /// Süren ve kuyruktaki fazları anında bitirir (efekt olayı yayınlamadan).
        /// Yenilgi çöküşünden önce çağrılır: enkaz bloklarına artık oynatma dokunmaz.
        public void FinishPlayback()
        {
            Flush();
        }

        public void Tick(float dt)
        {
            if (current != null)
            {
                phaseTime += dt;
                if (phaseTime < current.Duration) return;
                EndPhase();
            }
            while (current == null && phases.Count > 0)
            {
                current = phases.Dequeue();
                phaseTime = 0f;
                BeginPhase(current, true);
                if (current.Duration <= 0f) EndPhase();
            }
        }

        void Flush()
        {
            if (current != null) EndPhase();
            while (phases.Count > 0)
            {
                current = phases.Dequeue();
                BeginPhase(current, false);
                EndPhase();
            }
        }

        static PhaseKind KindOf(EventKind kind)
        {
            switch (kind)
            {
                case EventKind.Swapped:
                case EventKind.Rejected: return PhaseKind.Swap;
                case EventKind.SpecialFired: return PhaseKind.Fire;
                case EventKind.Matched:
                case EventKind.SpecialCreated: return PhaseKind.Pop;
                case EventKind.Shifted:
                case EventKind.Spawned: return PhaseKind.Rise;
                case EventKind.RowEmerged: return PhaseKind.Flash;
                default: return PhaseKind.Shuffle;
            }
        }

        static float DurationOf(PhaseKind kind, EventKind first)
        {
            switch (kind)
            {
                case PhaseKind.Swap: return first == EventKind.Rejected ? RejectTime : SwapTime;
                case PhaseKind.Fire: return FireTime;
                case PhaseKind.Pop: return PopTime;
                case PhaseKind.Rise: return RiseTime;
                case PhaseKind.Flash: return 0f;
                default: return ShuffleTime;
            }
        }

        void BeginPhase(Phase p, bool animate)
        {
            touched.Clear();
            int popCount = 0, chain = 0;
            Vector3 popSum = Vector3.zero;

            for (int i = 0; i < p.Events.Count; i++)
            {
                var e = p.Events[i];
                if (animate && EventStarted != null) EventStarted(e, CellWorld(e.Col, e.Row));
                switch (e.Kind)
                {
                    case EventKind.Swapped:
                    {
                        var a = At(e.Col, e.Row);
                        var b = At(e.Col2, e.Row2);
                        grid[Index(e.Col, e.Row)] = b;
                        grid[Index(e.Col2, e.Row2)] = a;
                        Move(a, e.Col, e.Row, e.Col2, e.Row2, p.Duration, animate);
                        Move(b, e.Col2, e.Row2, e.Col, e.Row, p.Duration, animate);
                        break;
                    }
                    case EventKind.Rejected:
                        if (animate)
                        {
                            Bounce(At(e.Col, e.Row), e.Col, e.Row, e.Col2, e.Row2, p.Duration);
                            Bounce(At(e.Col2, e.Row2), e.Col2, e.Row2, e.Col, e.Row, p.Duration);
                        }
                        break;
                    case EventKind.SpecialCreated:
                    {
                        var b = At(e.Col, e.Row);
                        b.SetCell(e.Color, e.Special);
                        touched.Add(b);
                        if (animate) Punch(b, p.Duration);
                        break;
                    }
                    case EventKind.Matched:
                    {
                        int idx = Index(e.Col, e.Row);
                        var b = grid[idx];
                        grid[idx] = null;
                        if (b == null) break;
                        popping.Add(b);
                        popCount++;
                        popSum += CellWorld(e.Col, e.Row);
                        chain = Math.Max(chain, e.Chain);
                        if (animate) Pop(b, p.Duration);
                        break;
                    }
                    case EventKind.Shifted:
                    {
                        var b = At(e.Col, e.Row);
                        grid[Index(e.Col2, e.Row2)] = b;
                        if (b == null) break;
                        b.SetCell(e.Color, e.Special);
                        MoveRow(b, e.Col, e.Row, e.Row2, p.Duration, animate);
                        break;
                    }
                    case EventKind.Spawned:
                    {
                        var b = Take();
                        b.SetCell(e.Color, Special.None);
                        grid[Index(e.Col, e.Row)] = b;
                        b.Place(e.Col, e.Row + 1);
                        MoveRow(b, e.Col, e.Row + 1, e.Row, p.Duration, animate);
                        break;
                    }
                    case EventKind.Shuffled:
                    {
                        var b = At(e.Col, e.Row);
                        b.SetCell(e.Color, e.Special);
                        touched.Add(b);
                        b.TargetCol = e.Col; b.TargetRow = e.Row;
                        if (animate) Hop(b, e.Col, e.Row, p.Duration);
                        break;
                    }
                }
            }

            if (animate && p.Kind == PhaseKind.Pop && popCount > 0 && PopStarted != null)
                PopStarted(popCount, chain, popSum / popCount);
        }

        void EndPhase()
        {
            for (int i = 0; i < popping.Count; i++) Give(popping[i]);
            popping.Clear();
            for (int i = 0; i < touched.Count; i++)
            {
                var b = touched[i];
                b.KillAnim();
                b.SetPop(1f);
                b.Place(b.TargetCol, b.TargetRow);
            }
            touched.Clear();
            current = null;
            UpdateVisibility();
        }

        void UpdateVisibility()
        {
            int playable = Mathf.FloorToInt(Height);
            for (int i = 0; i < grid.Length; i++)
            {
                var b = grid[i];
                if (b == null) continue;
                int row = i / Board.Cols;
                b.SetVisible(row <= playable);
                b.SetDim(row < playable ? 1f : PreviewDim);
            }
        }

        BlockView Take()
        {
            BlockView b;
            if (pool.Count > 0)
            {
                b = pool.Pop();
                b.gameObject.SetActive(true);
            }
            else
            {
                b = BlockView.Create(transform, blockMat);
            }
            b.SetPop(1f);
            b.SetSquash(Vector3.one);
            b.SetFlash(0f);
            b.Generation++;
            return b;
        }

        void Give(BlockView b)
        {
            b.KillAnim();
            b.SetPop(1f);
            b.gameObject.SetActive(false);
            pool.Push(b);
        }

        void Move(BlockView b, int c0, int r0, int c1, int r1, float dur, bool animate)
        {
            touched.Add(b);
            b.TargetCol = c1; b.TargetRow = r1;
            if (!animate) return;
            float a0 = c0 * TowerGeometry.ColumnDegrees, a1 = c1 * TowerGeometry.ColumnDegrees;
            float y0 = BlockView.RowY(r0), y1 = BlockView.RowY(r1);
            b.KillAnim();
            b.Anim = Tween.Run(dur, k => b.SetPose(Mathf.LerpAngle(a0, a1, k), Mathf.Lerp(y0, y1, k)), null, Ease.InOut);
        }

        void MoveRow(BlockView b, int col, int r0, int r1, float dur, bool animate)
        {
            Move(b, col, r0, col, r1, dur, animate);
        }

        void Bounce(BlockView b, int c0, int r0, int c1, int r1, float dur)
        {
            float a0 = c0 * TowerGeometry.ColumnDegrees, a1 = c1 * TowerGeometry.ColumnDegrees;
            float y0 = BlockView.RowY(r0), y1 = BlockView.RowY(r1);
            b.KillAnim();
            b.Anim = Tween.Run(dur, k =>
            {
                float t = (k < 0.5f ? k : 1f - k) * 2f * 0.6f;
                b.SetPose(Mathf.LerpAngle(a0, a1, t), Mathf.Lerp(y0, y1, t));
            }, () => b.Place(c0, r0), Ease.Linear);
        }

        void Pop(BlockView b, float dur)
        {
            b.KillAnim();
            b.Anim = Tween.Run(dur, k => b.SetPop(k < 0.35f ? 1f + k / 0.35f * 0.25f : 1.25f * (1f - (k - 0.35f) / 0.65f)), null, Ease.Linear);
        }

        void Punch(BlockView b, float dur)
        {
            b.KillAnim();
            b.Anim = Tween.Run(dur, k => b.SetPop(1f + Mathf.Sin(k * Mathf.PI) * 0.3f), null, Ease.Linear);
        }

        void Hop(BlockView b, int col, int row, float dur)
        {
            float y = BlockView.RowY(row);
            float a = col * TowerGeometry.ColumnDegrees;
            b.KillAnim();
            b.Anim = Tween.Run(dur, k => b.SetPose(a, y + Mathf.Sin(k * Mathf.PI) * 0.18f), null, Ease.Linear);
        }
    }
}
