using UnityEngine;

namespace Wreckyard.Core
{
    // What a player wants to do this frame. BuildCursor reads this and never touches a device.
    public struct CursorCommand
    {
        public Vector2Int MoveStep;     // gamepad: move one cell
        public int RotateDirection;     // -1, 0 or 1
        public bool PlaceRequested;

        public bool HasPointer;         // true when the mouse moved this frame
        public Vector3 PointerWorld;    // where the mouse is in the world
    }
}