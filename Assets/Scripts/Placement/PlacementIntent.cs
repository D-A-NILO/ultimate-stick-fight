using UnityEngine;

namespace Wreckyard.Core
{
    public readonly struct PlacementIntent
    {
        public const int NoSlot = -1;

        private readonly int placeSlot;

        public PlacementIntent(Vector2Int moveStep, int rotateDirection, int placeSlot, bool bombRequested, bool clearRequested)
        {
            MoveStep = new Vector2Int(Mathf.Clamp(moveStep.x, -1, 1), Mathf.Clamp(moveStep.y, -1, 1));
            RotateDirection = Mathf.Clamp(rotateDirection, -1, 1);
            HasPlaceSlot = placeSlot >= 0;
            this.placeSlot = HasPlaceSlot ? placeSlot : NoSlot;
            BombRequested = bombRequested;
            ClearRequested = clearRequested;
        }

        public static PlacementIntent None => default;

        public Vector2Int MoveStep { get; }

        public int RotateDirection { get; }

        public bool HasPlaceSlot { get; }

        public int PlaceSlot => HasPlaceSlot ? placeSlot : NoSlot;

        public bool BombRequested { get; }

        public bool ClearRequested { get; }
    }
}
