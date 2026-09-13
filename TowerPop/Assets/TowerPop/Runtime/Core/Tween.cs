// DepoStack Core/Tween.cs'in genişletilmiş hali: gecikme ve tek tek iptal.
// Coroutine yok; GameRoot her kare Tween.Step(dt) çağırır.
using System;
using System.Collections.Generic;

namespace TowerPop
{
    public sealed class Tw
    {
        public float T;
        public float Delay;
        public float Dur;
        public Action<float> Up;
        public Action Done;
        public Func<float, float> EaseFn;
        public bool Dead;

        public void Kill() { Dead = true; }
    }

    public static class Tween
    {
        static readonly List<Tw> List = new List<Tw>(256);

        public static Tw Run(float dur, Action<float> up, Action done = null, Func<float, float> ease = null, float delay = 0f)
        {
            var tw = new Tw { Dur = dur, Up = up, Done = done, EaseFn = ease ?? Ease.Out, Delay = delay };
            List.Add(tw);
            return tw;
        }

        public static void Step(float dt)
        {
            for (int i = List.Count - 1; i >= 0; i--)
            {
                if (i >= List.Count) continue;
                var tw = List[i];
                if (tw.Dead) { List.RemoveAt(i); continue; }
                if (tw.Delay > 0f) { tw.Delay -= dt; continue; }
                tw.T += dt;
                float k = tw.Dur <= 0f ? 1f : Math.Min(1f, tw.T / tw.Dur);
                if (tw.Up != null) tw.Up(tw.EaseFn(k));
                if (k >= 1f && !tw.Dead)
                {
                    tw.Dead = true;
                    if (tw.Done != null) tw.Done();
                }
            }
        }

        public static void KillAll() { List.Clear(); }
        public static int Count { get { return List.Count; } }
    }
}
