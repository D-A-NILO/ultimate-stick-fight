using UnityEngine;

namespace Wreckyard.Core
{
    public sealed class HoldRepeat
    {
        private Vector2Int heldDirection;
        private float timeUntilRepeat;

        public Vector2Int Tick(Vector2Int direction, float deltaTime, float initialDelay, float repeatRate)
        {
            if (direction == Vector2Int.zero)
            {
                Reset();
                return Vector2Int.zero;
            }

            Vector2Int newlyPressed = NewlyPressed(heldDirection, direction);
            heldDirection = direction;

            if (newlyPressed != Vector2Int.zero)
            {
                timeUntilRepeat = Mathf.Max(0f, initialDelay);
                return newlyPressed;
            }

            if (repeatRate <= 0f)
            {
                return Vector2Int.zero;
            }

            timeUntilRepeat -= deltaTime;
            if (timeUntilRepeat > 0f)
            {
                return Vector2Int.zero;
            }

            float repeatInterval = direction.magnitude / repeatRate;
            timeUntilRepeat = Mathf.Max(0f, timeUntilRepeat + repeatInterval);
            return direction;
        }

        public void Reset()
        {
            heldDirection = Vector2Int.zero;
            timeUntilRepeat = 0f;
        }

        private static Vector2Int NewlyPressed(Vector2Int previous, Vector2Int current)
        {
            return new Vector2Int(
                current.x != previous.x ? current.x : 0,
                current.y != previous.y ? current.y : 0);
        }
    }
}
