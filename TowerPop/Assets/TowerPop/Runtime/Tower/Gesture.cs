using UnityEngine;

namespace TowerPop
{
    public static class Gesture
    {
        public enum TouchStart { Rotate, Block, Ignore }

        /// Kule dışı dokunuş dönmedir; oynanabilir satırdaki blok swap'tır; soluk önizleme
        /// satırı ya da başka oynanamaz satır üzerindeki dokunuş hiçbir şey yapmaz.
        public static TouchStart ClassifyStart(bool picked, int row, int playableRows)
        {
            if (!picked) return TouchStart.Rotate;
            return row < playableRows ? TouchStart.Block : TouchStart.Ignore;
        }

        /// neighborDirs: ekran uzayında hücreden komşulara yönler. En iyi eşleşen
        /// komşunun indeksi; kaydırma kısa ya da hiçbir yöne yeterince yakın değilse -1.
        public static int BestNeighbor(Vector2 swipe, Vector2[] neighborDirs, float minLength, float minCos)
        {
            if (swipe.magnitude < minLength) return -1;
            Vector2 s = swipe.normalized;
            int best = -1;
            float bestDot = minCos;
            for (int i = 0; i < neighborDirs.Length; i++)
            {
                if (neighborDirs[i].sqrMagnitude < 1e-6f) continue;
                float dot = Vector2.Dot(s, neighborDirs[i].normalized);
                if (dot > bestDot) { best = i; bestDot = dot; }
            }
            return best;
        }

        public static float SnapYaw(float yaw)
        {
            return Mathf.Round(yaw / 45f) * 45f;
        }

        /// 1920 px yükseklikte 1 px = 0.25°.
        public static float RotateDegrees(float dxPx, float screenHeight)
        {
            return dxPx * (1920f / Mathf.Max(1f, screenHeight)) * 0.25f;
        }

        public static float MinSwipePx(float screenHeight)
        {
            return screenHeight * 0.02f;
        }
    }
}
