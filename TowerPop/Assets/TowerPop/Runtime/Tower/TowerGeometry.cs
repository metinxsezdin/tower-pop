using TowerPop.Logic;
using UnityEngine;

namespace TowerPop
{
    /// Kule kökünün yerel uzayı: y = 0 kulenin tepesi, satırlar aşağı iner.
    public static class TowerGeometry
    {
        public const float OuterRadius = 1.25f;
        public const float InnerRadius = 0.78f;
        public const float RingHeight = 0.55f;
        public const float ColumnDegrees = 45f;

        public static float MidRadius { get { return (OuterRadius + InnerRadius) * 0.5f; } }

        public static Vector3 CellCenterLocal(int col, int row)
        {
            return OnRadius(col, row, MidRadius);
        }

        public static Vector3 CellOuterLocal(int col, int row)
        {
            return OnRadius(col, row, OuterRadius);
        }

        public static float TopLocalY(float h)
        {
            return h * RingHeight;
        }

        static Vector3 OnRadius(int col, int row, float radius)
        {
            float a = col * ColumnDegrees * Mathf.Deg2Rad;
            return new Vector3(Mathf.Sin(a) * radius, -(row + 0.5f) * RingHeight, Mathf.Cos(a) * radius);
        }

        /// Işın kök yerel uzayında olmalı. Dış silindirin kameraya yakın yüzeyi.
        public static bool Pick(Ray localRay, out int col, out int row)
        {
            col = -1; row = -1;
            Vector3 o = localRay.origin, d = localRay.direction;
            float a = d.x * d.x + d.z * d.z;
            if (a < 1e-6f) return false;
            float b = 2f * (o.x * d.x + o.z * d.z);
            float c = o.x * o.x + o.z * o.z - OuterRadius * OuterRadius;
            float disc = b * b - 4f * a * c;
            if (disc < 0f) return false;
            float sq = Mathf.Sqrt(disc);
            float t = (-b - sq) / (2f * a);
            if (t < 0f) t = (-b + sq) / (2f * a);
            if (t < 0f) return false;

            Vector3 p = o + d * t;
            float angle = Mathf.Atan2(p.x, p.z) * Mathf.Rad2Deg;
            col = Board.Wrap(Mathf.RoundToInt(angle / ColumnDegrees));
            row = Mathf.FloorToInt(-p.y / RingHeight);
            return row >= 0 && row < Board.Rows;
        }
    }
}
