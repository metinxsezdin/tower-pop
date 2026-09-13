using System;
using TowerPop.Logic;
using UnityEngine;

namespace TowerPop
{
    public sealed class TowerInput : MonoBehaviour
    {
        enum PointerPhase { None, Began, Moved, Ended }

        public bool Locked;
        public event Action<int, int, int, int> SwapRequested;
        public event Action Touched;
        /// Oyuncu sürükleyerek kuleyi döndürdü.
        public event Action Rotated;

        /// Parmak basılı ya da bırakma sonrası sütuna oturma sürüyor.
        /// Property değil metot: Playworks TRACE'i 'I' ile başlayan getter'larda bozuk JS üretiyor.
        public bool IsInteracting() { return swipe.Active || (snap != null && !snap.Dead); }

        readonly SwipeInterpreter swipe = new SwipeInterpreter();
        readonly Vector2[] dirs = new Vector2[4];
        TowerView view;
        Camera cam;
        int fingerId = -1;
        bool mouseDown;
        Tw snap;
        bool queued;
        int qc1, qr1, qc2, qr2;
        BlockView qb1, qb2;
        int qg1, qg2;

        public void Init(TowerView towerView, Camera camera)
        {
            view = towerView;
            cam = camera;
        }

        public void Tick(float dt)
        {
            Vector2 pos;
            var phase = Poll(out pos);
            swipe.MinSwipePx = Gesture.MinSwipePx(Screen.height);

            if (phase == PointerPhase.Began && !Locked)
            {
                if (Touched != null) Touched();
                BeginAt(pos);
            }
            else if (phase == PointerPhase.Moved && swipe.Active)
            {
                float dx;
                int n = swipe.Move(pos, out dx);
                if (n >= 0) Request(n);
                if (dx != 0f)
                {
                    view.SetYaw(view.Yaw + Gesture.RotateDegrees(dx, Screen.height));
                    if (Rotated != null) Rotated();
                }
            }
            else if (phase == PointerPhase.Ended && swipe.Active)
            {
                bool wasRotating = !swipe.OnBlock;
                swipe.End();
                if (wasRotating) SnapYaw();
            }

            if (queued && !view.Busy)
            {
                queued = false;
                bool valid = QueuedSwap.IsStillValid(view, qc1, qr1, qb1, qg1, qc2, qr2, qb2, qg2);
                qb1 = null;
                qb2 = null;
                if (valid && SwapRequested != null) SwapRequested(qc1, qr1, qc2, qr2);
            }
        }

        void BeginAt(Vector2 pos)
        {
            Ray ray = cam.ScreenPointToRay(pos);
            var t = view.transform;
            var local = new Ray(t.InverseTransformPoint(ray.origin), t.InverseTransformDirection(ray.direction));
            int col, row;
            bool picked = TowerGeometry.Pick(local, out col, out row);
            var start = Gesture.ClassifyStart(picked, row, view.Board.PlayableRows);
            if (start == Gesture.TouchStart.Ignore) return;

            bool hit = start == Gesture.TouchStart.Block;
            if (hit)
            {
                Vector2 center = cam.WorldToScreenPoint(view.CellWorld(col, row));
                dirs[0] = (Vector2)cam.WorldToScreenPoint(view.CellWorld(col + 1, row)) - center;
                dirs[1] = (Vector2)cam.WorldToScreenPoint(view.CellWorld(col - 1, row)) - center;
                dirs[2] = row > 0 ? (Vector2)cam.WorldToScreenPoint(view.CellWorld(col, row - 1)) - center : Vector2.zero;
                dirs[3] = row + 1 < view.Board.PlayableRows ? (Vector2)cam.WorldToScreenPoint(view.CellWorld(col, row + 1)) - center : Vector2.zero;
            }
            else
            {
                if (snap != null) snap.Kill();
            }
            swipe.Begin(pos, hit, col, row, dirs);
        }

        void Request(int neighbor)
        {
            int c1 = swipe.Col, r1 = swipe.Row;
            int c2 = c1, r2 = r1;
            switch (neighbor)
            {
                case 0: c2 = c1 + 1; break;
                case 1: c2 = c1 - 1; break;
                case 2: r2 = r1 - 1; break;
                default: r2 = r1 + 1; break;
            }
            qc1 = c1; qr1 = r1; qc2 = c2; qr2 = r2;
            // Oynatma sürerken istenen swap sonradan gönderilir: istenen blokları ve nesillerini hatırla.
            qb1 = BlockAt(c1, r1);
            qb2 = BlockAt(c2, r2);
            qg1 = qb1 != null ? qb1.Generation : -1;
            qg2 = qb2 != null ? qb2.Generation : -1;
            queued = true;
        }

        BlockView BlockAt(int col, int row)
        {
            return row >= 0 && row < Board.Rows ? view.At(col, row) : null;
        }

        void SnapYaw()
        {
            float from = view.Yaw;
            float to = Gesture.SnapYaw(from);
            if (snap != null) snap.Kill();
            snap = Tween.Run(0.25f, k => view.SetYaw(Mathf.LerpUnclamped(from, to, k)), null, Ease.OutBack);
        }

        PointerPhase Poll(out Vector2 pos)
        {
            pos = Vector2.zero;
            if (Input.touchCount > 0)
            {
                for (int i = 0; i < Input.touchCount; i++)
                {
                    var touch = Input.GetTouch(i);
                    if (fingerId < 0 && touch.phase == TouchPhase.Began)
                    {
                        fingerId = touch.fingerId;
                        pos = touch.position;
                        return PointerPhase.Began;
                    }
                    if (touch.fingerId != fingerId) continue;
                    pos = touch.position;
                    if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                    {
                        fingerId = -1;
                        return PointerPhase.Ended;
                    }
                    return PointerPhase.Moved;
                }
                return PointerPhase.None;
            }
            if (fingerId >= 0)
            {
                fingerId = -1;
                return PointerPhase.Ended;
            }

            pos = Input.mousePosition;
            if (Input.GetMouseButtonDown(0)) { mouseDown = true; return PointerPhase.Began; }
            if (mouseDown && Input.GetMouseButton(0)) return PointerPhase.Moved;
            if (mouseDown && Input.GetMouseButtonUp(0)) { mouseDown = false; return PointerPhase.Ended; }
            return PointerPhase.None;
        }
    }
}
