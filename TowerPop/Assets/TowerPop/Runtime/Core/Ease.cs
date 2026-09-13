using UnityEngine;

namespace TowerPop
{
    public static class Ease
    {
        public static float Linear(float k) { return k; }
        public static float In(float k) { return k * k * k; }
        public static float Out(float k) { float i = 1f - k; return 1f - i * i * i; }
        public static float InOut(float k) { return k < 0.5f ? 4f * k * k * k : 1f - Mathf.Pow(-2f * k + 2f, 3f) * 0.5f; }

        public static float OutBack(float k)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            float x = k - 1f;
            return 1f + c3 * x * x * x + c1 * x * x;
        }
    }
}
