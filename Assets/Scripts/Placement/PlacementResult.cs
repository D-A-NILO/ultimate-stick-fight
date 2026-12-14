namespace Wreckyard.Core
{
    // Outcome of a placement check.
    public enum PlacementResult
    {
        Ok,
        OutOfBounds,
        BlockedByPlaced,
        BlockedByPermanent,     // a permanent platform or trap (see GridOccupancy.MarkPermanent)
        InSpawnZone
    }
}
