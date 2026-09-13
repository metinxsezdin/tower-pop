namespace TowerPop.Logic
{
    public enum EventKind { Swapped, Rejected, Matched, Shifted, Spawned, RowEmerged, SpecialCreated, SpecialFired, Shuffled }

    public struct BoardEvent
    {
        public EventKind Kind;
        public int Col;
        public int Row;
        public int Col2;
        public int Row2;
        public int Color;
        public int Chain;
        public Special Special;

        public override string ToString()
        {
            return Kind + " (" + Col + "," + Row + ")->(" + Col2 + "," + Row2 + ") c=" + Color + " ch=" + Chain + " " + Special;
        }
    }

    public struct MoveResult
    {
        public bool Accepted;
        public int Cleared;
        public int PushUnits;
        public int MaxChain;
    }
}
