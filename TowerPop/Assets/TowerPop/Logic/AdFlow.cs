using System;

namespace TowerPop.Logic
{
    public enum AdState { Tutorial, Playing, Won, Lost, RetryPrompt, EndCard }

    /// Reklamın durum makinesi. Süreler reklam başından; tur sayacı ilk hamleyle başlar.
    public sealed class AdFlow
    {
        public const float OutroSeconds = 2.2f;

        public AdState State { get; private set; }
        public float AdElapsed { get; private set; }
        public float RoundLeft { get; private set; }
        public bool RetryUsed { get; private set; }
        public bool Won { get; private set; }

        public event Action<AdState> Changed;

        float stateTime;

        public void Start()
        {
            AdElapsed = 0f;
            RoundLeft = AdRules.RoundSeconds;
            RetryUsed = false;
            Won = false;
            Go(AdState.Tutorial);
        }

        public void OnFirstMove()
        {
            if (State == AdState.Tutorial) Go(AdState.Playing);
        }

        public void Tick(float realDt, bool lost)
        {
            AdElapsed += realDt;
            if (State == AdState.EndCard) return;
            if (AdRules.HardCapReached(AdElapsed))
            {
                Go(AdState.EndCard);
                return;
            }

            stateTime += realDt;
            switch (State)
            {
                case AdState.Playing:
                    RoundLeft = Math.Max(0f, RoundLeft - realDt);
                    if (lost) { Won = false; Go(AdState.Lost); }
                    else if (RoundLeft <= 0f) { Won = true; Go(AdState.Won); }
                    break;
                case AdState.Won:
                    if (stateTime >= OutroSeconds) Go(AdState.EndCard);
                    break;
                case AdState.Lost:
                    if (stateTime >= OutroSeconds)
                        Go(AdRules.CanRetry(AdElapsed, RetryUsed) ? AdState.RetryPrompt : AdState.EndCard);
                    break;
            }
        }

        public void AcceptRetry()
        {
            if (State != AdState.RetryPrompt) return;
            RetryUsed = true;
            RoundLeft = AdRules.RetryRoundSeconds(AdElapsed);
            Go(AdState.Playing);
        }

        void Go(AdState next)
        {
            State = next;
            stateTime = 0f;
            if (Changed != null) Changed(next);
        }
    }
}
