using TowerPop.Logic;
using UnityEngine;

namespace TowerPop
{
    public sealed class GameRoot : MonoBehaviour
    {
        public const uint Seed = 20260913u;
        static readonly Vector3 BedLanding = new Vector3(-3.4f, 1.1f, 3.2f);
        const float HintDelay = 3f;

        public AdFlow Flow { get; private set; }
        public Board Board { get; private set; }
        public Rise Rise { get; private set; }
        public TowerView View { get; private set; }
        public Hud Hud { get; private set; }
        public float DisplayHeight { get; private set; }

        World world;
        TowerInput input;
        Juice juice;
        RobotRig robot;
        LampRig lamp;
        ChestRig chest;
        SwayRig sway;
        Tw hintTurn;
        float heightVel;
        float hintIdle;
        bool booted;
        bool paused;
        bool sinking;
        bool closed;

        void Start() { Boot(); }
        void Update() { Step(Time.unscaledDeltaTime); }

        void OnDestroy()
        {
            PlayworksBridge.Paused -= OnPaused;
            PlayworksBridge.Resumed -= OnResumed;
        }

        public void Boot()
        {
            if (booted) return;
            booted = true;
            PlayworksBridge.Hook();
            PlayworksBridge.Paused += OnPaused;
            PlayworksBridge.Resumed += OnResumed;
            Flow = new AdFlow();
            Flow.Changed += OnState;
            BuildSession();
            Flow.Start();
        }

        void OnPaused() { paused = true; }
        void OnResumed() { paused = false; }

        void BuildSession()
        {
            Tween.KillAll();
            if (world != null) Kill(world.Root.gameObject);
            if (Hud != null) Kill(Hud.Root);

            world = WorldBuilder.Build(transform);
            Board = TutorialBoard.Create(new Feeder(Seed), Seed);
            Rise = new Rise(new RiseConfig());
            Rise.Paused = true;
            DisplayHeight = Rise.H;
            heightVel = 0f;
            sinking = false;
            closed = false;
            hintIdle = 0f;

            View = WorldBuilder.AttachTower(world, Board, Rise.H);
            input = world.Root.gameObject.AddComponent<TowerInput>();
            input.Init(View, world.Camera);
            input.SwapRequested += OnSwapRequested;
            input.Touched += OnTouched;

            juice = new Juice(world, View);
            juice.Scored += OnScored;
            robot = new RobotRig(world.Robot);
            lamp = new LampRig(world.Lamp);
            chest = new ChestRig(world.Chest);
            chest.Open();
            sway = new SwayRig(world.Wobble);

            Hud = new Hud(world.Camera);
            Hud.SetTimer(AdRules.RoundSeconds);
            Hud.SetDanger(Rise.Danger);
            Hud.HideBanner();
        }

        public void Step(float rawDt)
        {
            if (!booted || paused) return;
            float realDt = Mathf.Min(rawDt, 0.05f);
            juice.Tick(realDt);
            float dt = realDt * juice.TimeScale;
            Tween.Step(dt);
            Flow.Tick(realDt, Rise.Lost);

            if (Flow.State == AdState.Playing)
            {
                Rise.Tick(dt);
                SyncPlayableRows();
                hintIdle += realDt;
                if (hintIdle > HintDelay && !View.Busy && !Hud.HandVisible) ShowHint();
            }
            if (Flow.State == AdState.Tutorial || Flow.State == AdState.Playing) Hud.SetTimer(Flow.RoundLeft);

            StepHeight(dt);
            View.Tick(dt);
            input.Tick(dt);
            robot.Tick(dt, TowerGeometry.TopLocalY(Mathf.Max(0f, DisplayHeight)), Rise.Danger);
            lamp.Tick(dt, Rise.Danger);
            sway.Tick(dt, Rise.Danger);
            Hud.SetDanger(Rise.Danger);
            Hud.Tick(realDt);
        }

        public bool TrySwap(int c1, int r1, int c2, int r2)
        {
            if (Flow.State != AdState.Tutorial && Flow.State != AdState.Playing) return false;
            var res = Board.TrySwap(c1, r1, c2, r2);
            View.Enqueue(Board.Events);
            if (!res.Accepted) return false;
            hintIdle = 0f;
            Hud.HideHand();
            if (Flow.State == AdState.Tutorial) Flow.OnFirstMove();
            ApplyPush(res);
            return true;
        }

        public void Retry()
        {
            if (Flow.State != AdState.RetryPrompt) return;
            BuildSession();
            Flow.AcceptRetry();
        }

        void OnSwapRequested(int c1, int r1, int c2, int r2) { TrySwap(c1, r1, c2, r2); }

        void OnTouched()
        {
            hintIdle = 0f;
            if (Flow.State == AdState.Playing) Hud.HideHand();
        }

        void OnScored(int count, int chain, Vector3 pos)
        {
            Hud.Floater(pos, "+" + count);
        }

        void SyncPlayableRows()
        {
            int rows = Rise.PlayableRows;
            if (rows == Board.PlayableRows) return;
            var res = Board.SetPlayableRows(rows);
            View.Enqueue(Board.Events);
            ApplyPush(res);
        }

        void ApplyPush(MoveResult res)
        {
            if (res.PushUnits <= 0) return;
            Rise.PushBack(res.PushUnits);
            robot.Hop(res.PushUnits / 6f);
            sway.Kick(res.PushUnits / 8f);
            if (res.MaxChain >= 2) Hud.Combo(res.MaxChain);
        }

        /// Kritik altı yay: geri itmede kule sandığa yaylanarak gömülür.
        void StepHeight(float dt)
        {
            float target = sinking ? 0f : Rise.H;
            heightVel += ((target - DisplayHeight) * 90f - heightVel * 13f) * dt;
            DisplayHeight += heightVel * dt;
            if (!juice.Collapsing) View.SetHeight(Mathf.Max(0f, DisplayHeight));

            if (sinking && !closed && DisplayHeight < 0.3f)
            {
                closed = true;
                chest.Close(0.5f);
                robot.Celebrate();
                juice.Celebrate(world.Wobble.position + Vector3.up * 1.2f);
            }
        }

        void ShowHint()
        {
            int c1, r1, c2, r2;
            if (!Board.FindMove(out c1, out r1, out c2, out r2)) return;
            hintIdle = -1000f;
            float from = View.Yaw;
            float to = from + Mathf.DeltaAngle(from, 180f - c1 * TowerGeometry.ColumnDegrees);
            if (Mathf.Abs(to - from) < 1f)
            {
                ShowHandFor(c1, r1, c2, r2);
                return;
            }
            if (hintTurn != null) hintTurn.Kill();
            hintTurn = Tween.Run(0.4f, k => View.SetYaw(Mathf.Lerp(from, to, k)), () => ShowHandFor(c1, r1, c2, r2), Ease.InOut);
        }

        void ShowHandFor(int c1, int r1, int c2, int r2)
        {
            if (Flow.State != AdState.Tutorial && Flow.State != AdState.Playing) return;
            var cam = world.Camera;
            Hud.ShowHand(cam.WorldToScreenPoint(View.CellWorld(c1, r1)), cam.WorldToScreenPoint(View.CellWorld(c2, r2)));
        }

        void OnState(AdState state)
        {
            switch (state)
            {
                case AdState.Tutorial:
                    Hud.ShowBanner("SWIPE TO MATCH!");
                    ShowHandFor(TutorialBoard.MoveCol, TutorialBoard.FromRow, TutorialBoard.MoveCol, TutorialBoard.ToRow);
                    break;
                case AdState.Playing:
                    Rise.Paused = false;
                    input.Locked = false;
                    hintIdle = 0f;
                    Hud.HideBanner();
                    break;
                case AdState.Won:
                    input.Locked = true;
                    Rise.Paused = true;
                    Hud.HideHand();
                    sinking = true;
                    break;
                case AdState.Lost:
                    input.Locked = true;
                    Rise.Paused = true;
                    Hud.HideHand();
                    lamp.Bonk();
                    sway.Freeze();
                    juice.Collapse();
                    robot.Launch(BedLanding, 1.2f);
                    break;
                case AdState.RetryPrompt:
                    Hud.ShowRetry(Retry);
                    break;
                case AdState.EndCard:
                    input.Locked = true;
                    Rise.Paused = true;
                    Hud.ShowEndCard(Flow.Won, PlayworksBridge.InstallFullGame);
                    PlayworksBridge.GameEnded();
                    break;
            }
        }

        static void Kill(Object obj)
        {
            if (obj == null) return;
            if (Application.isPlaying) Destroy(obj);
            else DestroyImmediate(obj);
        }
    }
}
