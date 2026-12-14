namespace Wreckyard.Core
{
    public enum RemovalReason
    {
        Direct,     // Remove, UnmarkPermanent or RemoveSpawnPoint was called
        Bomb,
        Cleared,    // ClearPlaced was called
        Resized     // no longer fits after the grid shrank
    }
}
