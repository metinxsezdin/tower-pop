using UnityEngine;

namespace TowerPop
{
    /// TpRobotImport tarafından üretilir; elle düzenleme.
    public static class RobotModelInfo
    {
        /// Parça pivotları, robot rig uzayında (ayak tabanı merkezi = 0). Mesh'ler bu noktalara göre.
        public static readonly Vector3 HeadPivot = new Vector3(0f, 0.4205f, 0f);
        public static readonly Vector3 ArmLPivot = new Vector3(-0.1608f, 0.3171f, -0.0034f);
        public static readonly Vector3 ArmRPivot = new Vector3(0.1487f, 0.3292f, 0.0015f);
    }
}
