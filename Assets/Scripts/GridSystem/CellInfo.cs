namespace Wreckyard.Core
{
    public readonly struct CellInfo
    {
        internal CellInfo(CellState state, int itemId, int ownerIndex, bool isInSpawnZone)
        {
            State = state;
            ItemId = itemId;
            OwnerIndex = ownerIndex;
            IsInSpawnZone = isInSpawnZone;
        }

        public CellState State { get; }

        public int ItemId { get; }

        public int OwnerIndex { get; }

        public bool IsInSpawnZone { get; }
    }
}
