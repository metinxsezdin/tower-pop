using System;

namespace TowerPop.Logic
{
    /// Kulenin sandık ağzı üstündeki yüksekliği (h). Sürekli yükselir,
    /// eşleşmeler geri iter; uyarlanır çarpan h'yi hedef eğriye çeker.
    public sealed class Rise
    {
        public readonly RiseConfig Config;
        public float H { get; private set; }
        public float Elapsed { get; private set; }
        public float Adapt { get; private set; }
        public bool Paused;

        public Rise(RiseConfig config)
        {
            Config = config;
            Reset();
        }

        public bool Lost { get { return H >= Config.CeilingH; } }
        public float Danger { get { return Clamp01((H - Config.MinH) / (Config.CeilingH - Config.MinH)); } }
        public int PlayableRows { get { return (int)Math.Floor(H); } }

        public void Reset()
        {
            H = Config.StartH;
            Elapsed = 0f;
            Adapt = 1f;
            Paused = false;
        }

        public float SecondsPerRing(float t)
        {
            float k = Clamp01(t / Config.RampSeconds);
            return Config.StartSecondsPerRing + (Config.EndSecondsPerRing - Config.StartSecondsPerRing) * k;
        }

        public float TargetH(float t)
        {
            return Config.StartH + (Config.TargetPeakH - Config.StartH) * Clamp01(t / Config.TargetPeakTime);
        }

        public void Tick(float dt)
        {
            if (Paused || Lost || dt <= 0f) return;
            Elapsed += dt;
            float error = H - TargetH(Elapsed);
            Adapt += (error > 0f ? -1f : 1f) * Config.AdaptRate * dt;
            if (Adapt < Config.AdaptMin) Adapt = Config.AdaptMin;
            if (Adapt > Config.AdaptMax) Adapt = Config.AdaptMax;
            H += dt / SecondsPerRing(Elapsed) * Adapt;
            if (H > Config.CeilingH) H = Config.CeilingH;
        }

        public void PushBack(int units)
        {
            if (units <= 0) return;
            H = Math.Max(Config.MinH, H - Config.PushPerUnit * units);
        }

        public void SetHeight(float h)
        {
            H = Math.Min(Config.CeilingH, Math.Max(Config.MinH, h));
        }

        static float Clamp01(float v) { return v < 0f ? 0f : (v > 1f ? 1f : v); }
    }
}
