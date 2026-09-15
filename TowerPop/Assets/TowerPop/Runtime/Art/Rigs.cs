using UnityEngine;

namespace TowerPop
{
    public enum Mood { Calm, Worried, Panic }

    public static class Moods
    {
        public static Mood FromDanger(float danger)
        {
            if (danger < 0.5f) return Mood.Calm;
            if (danger < 0.8f) return Mood.Worried;
            return Mood.Panic;
        }
    }

    /// Robot animasyonu yalnızca ModelSlot parça adlarını kullanır.
    public sealed class RobotRig
    {
        /// Kule göbeğindeki platformun ortası (WorldBuilder.AttachTower).
        public const float FrontZ = 0f;
        /// Ünlem balonu kuyruk ucunun robot köküne göre yeri: kafanın sağ üst köşesi (Hud balonu kuyruk ucundan asar).
        static readonly Vector3 ExclaimOffset = new Vector3(0.24f, 0.9f, 0f) * Placeholders.RobotHeight;

        const float BlendSeconds = 0.25f;

        readonly ModelSlot slot;
        readonly Transform head, armL, armR;
        /// Rigli robotta (Mixamo) klipleri Animator oynatır; yoksa parçalar koddan döndürülür.
        readonly Animator animator;
        string playing;
        float time;
        float hopOffset;
        Tw hopTween;
        bool scripted;

        public Mood Mood { get; private set; }
        /// Panikte robotun üstünde ünlem balonu (Hud ekran uzayında çizer).
        public bool Exclaiming { get; private set; }
        public float ExclaimPulse { get; private set; }
        public Vector3 ExclaimWorld { get { return slot.transform.TransformPoint(ExclaimOffset); } }

        public RobotRig(ModelSlot robot)
        {
            slot = robot;
            head = robot.Part("head");
            armL = robot.Part("arm_l");
            armR = robot.Part("arm_r");
            animator = robot.GetComponentInChildren<Animator>();
            ExclaimPulse = 1f;
        }

        /// Durum adları TpRobotAnimSetup'taki klip adlarıyla aynı.
        void PlayState(string state)
        {
            if (animator == null || playing == state) return;
            playing = state;
#if UNITY_LUNA
            // Playworks'te Animator.CrossFade stub (hiçbir şey yapmaz); Play gerçek.
            animator.Play(state);
#else
            animator.CrossFade(state, BlendSeconds);
#endif
        }

        public void Tick(float dt, float topLocalY, float danger)
        {
            if (scripted) return;
            time += dt;
            Mood = Moods.FromDanger(danger);

            float arm, armWave, bob, look;
            switch (Mood)
            {
                case Mood.Calm:
                    arm = 20f; armWave = Mathf.Sin(time * 2f) * 6f; bob = Mathf.Sin(time * 3f) * 0.01f; look = 0f;
                    break;
                case Mood.Worried:
                    arm = 60f; armWave = Mathf.Sin(time * 6f) * 8f; bob = Mathf.Sin(time * 8f) * 0.02f; look = -15f;
                    break;
                default:
                    arm = 140f; armWave = Mathf.Sin(time * 18f) * 20f; bob = Mathf.Abs(Mathf.Sin(time * 14f)) * 0.06f; look = -25f;
                    break;
            }
            if (animator != null)
            {
                PlayState(Mood == Mood.Calm ? "idle" : Mood == Mood.Worried ? "worried" : "panic");
                bob = 0f; // klip kendi hareketini taşıyor
            }
            else
            {
                armL.localEulerAngles = new Vector3(0f, 0f, -(arm + armWave));
                armR.localEulerAngles = new Vector3(0f, 0f, arm - armWave);
                head.localEulerAngles = new Vector3(look, 0f, Mathf.Sin(time * 5f) * (Mood == Mood.Panic ? 8f : 2f));
            }

            Exclaiming = Mood == Mood.Panic;
            ExclaimPulse = 1f + Mathf.Abs(Mathf.Sin(time * 10f)) * 0.2f;

            slot.transform.localPosition = new Vector3(0f, topLocalY + bob + hopOffset, FrontZ);
            slot.transform.localRotation = Quaternion.identity;
        }

        public void Hop(float strength)
        {
            if (hopTween != null) hopTween.Kill();
            float s = Mathf.Clamp(strength, 0.3f, 2f);
            hopTween = Tween.Run(0.32f, k => hopOffset = Mathf.Sin(k * Mathf.PI) * 0.22f * s, () => hopOffset = 0f, Ease.Linear);
        }

        public void Celebrate()
        {
            scripted = true;
            Exclaiming = false;
            var t = slot.transform;
            Vector3 basePos = t.localPosition;
            bool animated = animator != null;
            if (animated) PlayState("celebrate");
            else
            {
                armL.localEulerAngles = new Vector3(0f, 0f, -160f);
                armR.localEulerAngles = new Vector3(0f, 0f, 160f);
                head.localEulerAngles = Vector3.zero;
            }
            Tween.Run(1.6f, k =>
            {
                float jumps = Mathf.Abs(Mathf.Sin(k * Mathf.PI * 3f));
                t.localPosition = basePos + Vector3.up * jumps * 0.45f;
                // Kutlama klibi kameraya dönük kalsın; parça robotunda eski tur dönüşü.
                if (!animated) t.localRotation = Quaternion.Euler(0f, k * 360f, 0f);
            }, null, Ease.Linear);
        }

        /// Yenilgi: robot dünyaya bırakılır ve kavisle hedefe uçar.
        public void Launch(Vector3 worldTarget, float duration)
        {
            scripted = true;
            Exclaiming = false;
            PlayState("panic");
            var t = slot.transform;
            t.SetParent(t.parent != null && t.parent.parent != null ? t.parent.parent : null, true);
            Vector3 from = t.position;
            Tween.Run(duration, k =>
            {
                Vector3 p = Vector3.Lerp(from, worldTarget, k);
                p.y += Mathf.Sin(k * Mathf.PI) * 2.2f;
                t.position = p;
                t.rotation = Quaternion.Euler(k * 540f, 0f, k * 200f);
            }, null, Ease.Linear);
        }
    }

    public sealed class ChestRig
    {
        const float OpenAngle = 110f;
        readonly Transform lid;
        Tw tween;

        public ChestRig(ModelSlot chest)
        {
            lid = chest.Part("lid");
        }

        public void Open()
        {
            if (tween != null) tween.Kill();
            lid.localEulerAngles = new Vector3(OpenAngle, 0f, 0f);
        }

        public void Close(float duration)
        {
            if (tween != null) tween.Kill();
            tween = Tween.Run(duration, k => lid.localEulerAngles = new Vector3(Mathf.LerpUnclamped(OpenAngle, 0f, k), 0f, 0f), null, Ease.OutBack);
        }
    }

    /// Yalnızca görsel yalpa: mantığı etkilemez. Genlik tehlikeyle büyür,
    /// eşleşmelerde sönümlü bir tekme eklenir.
    public sealed class SwayRig
    {
        readonly Transform wobble;
        float time;
        float kickAngle;
        float kickVelocity;
        bool frozen;

        public SwayRig(Transform wobbleRoot)
        {
            wobble = wobbleRoot;
        }

        public void Tick(float dt, float danger)
        {
            if (frozen) return;
            time += dt;
            // Kritik altı sönümlü yay: tekme 0.6 s'de söner.
            kickVelocity += (-60f * kickAngle - 7f * kickVelocity) * dt;
            kickAngle += kickVelocity * dt;
            float amp = Mathf.Lerp(0.3f, 3.5f, danger);
            float x = Mathf.Sin(time * 1.7f) * amp + kickAngle;
            float z = Mathf.Cos(time * 1.3f) * amp * 0.7f;
            wobble.localRotation = Quaternion.Euler(x, 0f, z);
        }

        public void Kick(float strength)
        {
            kickVelocity += 40f * Mathf.Clamp(strength, 0f, 3f);
        }

        public void Freeze()
        {
            frozen = true;
        }
    }
}
