using System;
using System.Collections.Generic;
using TowerPop.Logic;
using UnityEngine;

namespace TowerPop
{
    public sealed class Juice
    {
        struct Squash { public BlockView Block; public int Gen; public float Age; public float Strength; }
        struct Flash { public BlockView Block; public int Gen; public float Age; }
        sealed class Debris { public Transform T; public Vector3 Vel; public Vector3 Spin; }

        const float SquashTime = 0.24f;
        const float FlashTime = 0.3f;

        public float TimeScale { get; private set; }
        public bool Collapsing { get; private set; }
        public event Action<int, int, Vector3> Scored;

        readonly World world;
        readonly TowerView view;
        readonly Transform cam;
        readonly Vector3 camRest;
        readonly FxPool confetti;
        readonly FxPool sparks;
        readonly List<Squash> squashes = new List<Squash>(64);
        readonly List<Flash> flashes = new List<Flash>(16);
        readonly List<Debris> debris = new List<Debris>(128);
        float shake;
        float hitstop;

        public Juice(World w, TowerView towerView)
        {
            world = w;
            view = towerView;
            cam = w.Camera.transform;
            camRest = cam.position;
            TimeScale = 1f;
            confetti = new FxPool(w.Root, ProcMesh.Box(new Vector3(1f, 0.5f, 0.08f)), Mats.Solid(Color.white, 0.4f), 90);
            sparks = new FxPool(w.Root, ProcMesh.Sphere(0.5f, 8, 6), Mats.Emissive(Color.white, new Color(1f, 0.95f, 0.7f)), 40);
            view.EventStarted += OnEvent;
            view.PopStarted += OnPop;
        }

        public void Hitstop(float seconds) { hitstop = Mathf.Max(hitstop, seconds); TimeScale = 0.05f; }
        public void Shake(float amount) { shake = Mathf.Max(shake, amount); }

        void OnEvent(BoardEvent e, Vector3 pos)
        {
            switch (e.Kind)
            {
                case EventKind.Swapped:
                    AddSquash(view.At(e.Col, e.Row), 1f);
                    AddSquash(view.At(e.Col2, e.Row2), 1f);
                    Sfx.Play(Sfx.Swap, 0.6f, Sfx.Vary(1f, 0.05f));
                    break;
                case EventKind.Rejected:
                    Shake(0.05f);
                    Sfx.Play(Sfx.Reject, 0.7f);
                    break;
                case EventKind.Shifted:
                    if (e.Row2 < view.Board.PlayableRows) AddSquash(view.At(e.Col, e.Row), 0.35f);
                    break;
                case EventKind.RowEmerged:
                    for (int c = 0; c < Board.Cols; c++) AddFlash(view.At(c, e.Row));
                    Sfx.Play(Sfx.RowUp, 0.45f, Sfx.Vary(1f, 0.04f));
                    break;
                case EventKind.SpecialFired:
                    if (e.Special == Special.Blade)
                    {
                        for (int c = 0; c < Board.Cols; c++)
                            for (int k = 0; k < 2; k++)
                                sparks.Spawn(view.CellWorld(c, e.Row), UnityEngine.Random.insideUnitSphere * 2.5f, Vector3.zero, Palette.Block(e.Color), 0.35f, Vector3.one * 0.16f);
                        Shake(0.25f);
                        Hitstop(0.06f);
                        Sfx.Play(Sfx.Blade, 0.8f, Sfx.Vary(1f, 0.04f));
                    }
                    else
                    {
                        Burst(pos, 40, 7f);
                        Shake(0.4f);
                        Sfx.Play(Sfx.Bomb, 0.9f, Sfx.Vary(1f, 0.04f));
                        Hitstop(0.08f);
                    }
                    break;
            }
        }

        void OnPop(int count, int chain, Vector3 pos)
        {
            Burst(pos, Mathf.Min(60, count * 6), 4.5f + chain);
            // Zincir ilerledikçe pop tonu yükselir.
            Sfx.Play(Sfx.Pop, 0.8f, Sfx.Vary(Mathf.Min(1.7f, 1f + 0.1f * (chain - 1)), 0.04f));
            Shake(Mathf.Min(0.5f, 0.06f + 0.03f * count * chain));
            if (chain >= 2 || count >= 4) Hitstop(0.05f);
            if (Scored != null) Scored(count, chain, pos);
        }

        void Burst(Vector3 pos, int n, float speed)
        {
            for (int i = 0; i < n; i++)
            {
                Vector3 dir = UnityEngine.Random.insideUnitSphere;
                dir.y = Mathf.Abs(dir.y) + 0.4f;
                confetti.Spawn(pos, dir * speed, UnityEngine.Random.insideUnitSphere * 720f,
                    Palette.Blocks[UnityEngine.Random.Range(0, Palette.Blocks.Length)], UnityEngine.Random.Range(0.6f, 1.1f), Vector3.one * 0.14f);
            }
        }

        void AddSquash(BlockView b, float strength)
        {
            if (b == null) return;
            squashes.Add(new Squash { Block = b, Gen = b.Generation, Strength = strength });
        }

        void AddFlash(BlockView b)
        {
            if (b == null) return;
            flashes.Add(new Flash { Block = b, Gen = b.Generation });
        }

        public void Tick(float realDt)
        {
            if (hitstop > 0f)
            {
                hitstop -= realDt;
                TimeScale = hitstop > 0f ? 0.05f : 1f;
            }
            float dt = realDt * TimeScale;

            shake = Mathf.MoveTowards(shake, 0f, realDt * 2.5f);
            cam.position = shake > 0f ? camRest + UnityEngine.Random.insideUnitSphere * shake * 0.25f : camRest;

            for (int i = squashes.Count - 1; i >= 0; i--)
            {
                var s = squashes[i];
                s.Age += dt;
                bool valid = s.Block != null && s.Block.Generation == s.Gen;
                if (!valid || s.Age >= SquashTime)
                {
                    if (valid) s.Block.SetSquash(Vector3.one);
                    squashes.RemoveAt(i);
                    continue;
                }
                float k = Mathf.Sin(s.Age / SquashTime * Mathf.PI) * 0.16f * s.Strength;
                s.Block.SetSquash(new Vector3(1f + k, 1f - k, 1f + k));
                squashes[i] = s;
            }

            for (int i = flashes.Count - 1; i >= 0; i--)
            {
                var f = flashes[i];
                f.Age += dt;
                bool valid = f.Block != null && f.Block.Generation == f.Gen;
                if (!valid || f.Age >= FlashTime)
                {
                    if (valid) f.Block.SetFlash(0f);
                    flashes.RemoveAt(i);
                    continue;
                }
                f.Block.SetFlash((1f - f.Age / FlashTime) * 0.6f);
                flashes[i] = f;
            }

            confetti.Tick(dt, 9f, 1.2f);
            sparks.Tick(dt, 0f, 4f);

            for (int i = 0; i < debris.Count; i++)
            {
                var d = debris[i];
                d.Vel.y -= 14f * dt;
                Vector3 p = d.T.position + d.Vel * dt;
                if (p.y < 0.2f)
                {
                    p.y = 0.2f;
                    d.Vel = new Vector3(d.Vel.x * 0.6f, Mathf.Abs(d.Vel.y) * 0.35f, d.Vel.z * 0.6f);
                    d.Spin *= 0.6f;
                }
                d.T.position = p;
                d.T.rotation = d.T.rotation * Quaternion.Euler(d.Spin * dt);
            }
        }

        public void Celebrate(Vector3 pos)
        {
            Burst(pos, 80, 8f);
            Shake(0.2f);
        }

        /// Yenilgi: görünen bloklar kuleden kopar ve odaya saçılır.
        public void Collapse()
        {
            if (Collapsing) return;
            Collapsing = true;
            Shake(0.6f);
            Vector3 center = view.transform.position;
            foreach (var b in view.GetComponentsInChildren<BlockView>(false))
            {
                if (!b.Visible) continue;
                b.KillAnim();
                b.transform.SetParent(world.Root, true);
                Vector3 outward = b.transform.TransformPoint(new Vector3(0f, 0f, TowerGeometry.MidRadius)) - center;
                outward.y = 0f;
                var vel = outward.normalized * UnityEngine.Random.Range(2.5f, 5.5f) + Vector3.up * UnityEngine.Random.Range(3f, 7f);
                debris.Add(new Debris { T = b.transform, Vel = vel, Spin = UnityEngine.Random.insideUnitSphere * 400f });
            }

            // Robotun durduğu disk (WorldBuilder.AttachTower) de kuleyle birlikte düşer.
            var platform = view.transform.Find(WorldBuilder.PlatformName);
            if (platform != null)
            {
                platform.SetParent(world.Root, true);
                var vel = new Vector3(UnityEngine.Random.Range(-1.5f, 1.5f), UnityEngine.Random.Range(2f, 4f), UnityEngine.Random.Range(-2.5f, -1f));
                debris.Add(new Debris { T = platform, Vel = vel, Spin = new Vector3(UnityEngine.Random.Range(150f, 300f), 0f, UnityEngine.Random.Range(-200f, 200f)) });
            }
        }
    }
}
