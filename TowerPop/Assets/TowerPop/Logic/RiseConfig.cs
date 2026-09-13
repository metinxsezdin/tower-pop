namespace TowerPop.Logic
{
    /// Birim: halka (h) ve saniye. Başlangıç ayar değerleri; oynanarak ayarlanır.
    public sealed class RiseConfig
    {
        public float StartH = 6f;
        public float MinH = 4f;
        public float CeilingH = 10f;
        public float StartSecondsPerRing = 4f;
        public float EndSecondsPerRing = 2.5f;
        public float RampSeconds = 45f;
        public float PushPerUnit = 0.2f;
        public float AdaptMin = 0.6f;
        public float AdaptMax = 1.4f;
        public float AdaptRate = 0.35f;
        public float TargetPeakTime = 40f;
        public float TargetPeakH = 9f;
    }
}
