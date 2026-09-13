namespace TowerPop.Logic
{
    /// xorshift32 — her platformda aynı dizi (System.Random'a güvenmiyoruz).
    public sealed class Rng
    {
        uint state;

        public Rng(uint seed) { state = seed == 0 ? 0x9E3779B9u : seed; }

        public uint NextUInt()
        {
            uint x = state;
            x ^= x << 13;
            x ^= x >> 17;
            x ^= x << 5;
            state = x;
            return x;
        }

        public int Range(int maxExclusive) { return (int)(NextUInt() % (uint)maxExclusive); }

        public float Value() { return (NextUInt() & 0xFFFFFF) / 16777216f; }
    }
}
