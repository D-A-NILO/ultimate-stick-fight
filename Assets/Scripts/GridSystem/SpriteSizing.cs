using UnityEngine;

namespace Wreckyard.Core
{
    public static class SpriteSizing
    {
        // Scales and moves target so that its sprite covers worldSize, centred on worldCenter, whatever the
        // sprite's own size and pivot.
        public static void SetWorldSize(Transform target, Sprite sprite, Vector3 worldCenter, Vector2 worldSize)
        {
            Bounds bounds = sprite.bounds;
            var scale = new Vector3(worldSize.x / bounds.size.x, worldSize.y / bounds.size.y, 1f);

            Vector3 pivotOffset = Vector3.Scale(bounds.center, scale);
            var position = new Vector3(worldCenter.x - pivotOffset.x, worldCenter.y - pivotOffset.y, worldCenter.z);

            target.SetPositionAndRotation(position, Quaternion.identity);
            target.localScale = scale;
        }
    }
}
