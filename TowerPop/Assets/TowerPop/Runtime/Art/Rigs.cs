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
        const float FrontZ = -0.35f;

        readonly ModelSlot slot;
        readonly Transform head, armL, armR, exclaim;
        float time;
        float hopOffset;
        Tw hopTween;
        bool scripted;

        public Mood Mood { get; private set; }

        public RobotRig(ModelSlot robot)
        {
            slot = robot;
            head = robot.Part("head");
            armL = robot.Part("arm_l");
            armR = robot.Part("arm_r");
            exclaim = BuildExclaim(robot.transform);
            exclaim.gameObject.SetActive(false);
        }

        static Transform BuildExclaim(Transform parent)
        {
            var root = Placeholders.Node(parent, "fx_exclaim", new Vector3(0.32f, 1.05f, 0f), Vector3.zero);
            var bubbleMesh = ProcMesh.Sphere(0.5f, 14, 10);
            var boxMesh = ProcMesh.Box(Vector3.one);
            var red = Mats.Solid(Palette.DangerHigh, 0.5f);
            Placeholders.Part(root, "bubble", bubbleMesh, Mats.Solid(Color.white, 0.4f), Vector3.zero, new Vector3(0.3f, 0.3f, 0.12f), Vector3.zero);
            Placeholders.Part(root, "bar", boxMesh, red, new Vector3(0f, 0.035f, -0.07f), new Vector3(0.045f, 0.12f, 0.02f), Vector3.zero);
            Placeholders.Part(root, "dot", boxMesh, red, new Vector3(0f, -0.075f, -0.07f), new Vector3(0.045f, 0.045f, 0.02f), Vector3.zero);
            return root;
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
            armL.localEulerAngles = new Vector3(0f, 0f, -(arm + armWave));
            armR.localEulerAngles = new Vector3(0f, 0f, arm - armWave);
            head.localEulerAngles = new Vector3(look, 0f, Mathf.Sin(time * 5f) * (Mood == Mood.Panic ? 8f : 2f));

            bool panic = Mood == Mood.Panic;
            if (exclaim.gameObject.activeSelf != panic) exclaim.gameObject.SetActive(panic);
            if (panic) exclaim.localScale = Vector3.one * (1f + Mathf.Abs(Mathf.Sin(time * 10f)) * 0.2f);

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
            exclaim.gameObject.SetActive(false);
            var t = slot.transform;
            Vector3 basePos = t.localPosition;
            armL.localEulerAngles = new Vector3(0f, 0f, -160f);
            armR.localEulerAngles = new Vector3(0f, 0f, 160f);
            head.localEulerAngles = Vector3.zero;
            Tween.Run(1.6f, k =>
            {
                float jumps = Mathf.Abs(Mathf.Sin(k * Mathf.PI * 3f));
                t.localPosition = basePos + Vector3.up * jumps * 0.45f;
                t.localRotation = Quaternion.Euler(0f, k * 360f, 0f);
            }, null, Ease.Linear);
        }

        /// Yenilgi: robot dünyaya bırakılır ve kavisle hedefe uçar.
        public void Launch(Vector3 worldTarget, float duration)
        {
            scripted = true;
            exclaim.gameObject.SetActive(false);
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

    public sealed class LampRig
    {
        readonly Transform shade;
        float time;
        float bonk;

        public LampRig(ModelSlot lamp)
        {
            shade = lamp.Part("shade");
        }

        public void Tick(float dt, float danger)
        {
            time += dt;
            bonk = Mathf.MoveTowards(bonk, 0f, dt * 18f);
            float amp = Mathf.Lerp(2f, 14f, danger * danger) + bonk;
            shade.localEulerAngles = new Vector3(Mathf.Cos(time * 1.9f) * amp * 0.5f, 0f, Mathf.Sin(time * 2.4f) * amp);
        }

        public void Bonk()
        {
            bonk = 30f;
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
