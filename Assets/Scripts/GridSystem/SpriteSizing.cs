using System;
using UnityEngine;

namespace Wreckyard.Core
{
    public static class SpriteSizing
    {
        public static void SetWorldSize(Transform target, Sprite sprite, Vector3 worldCenter, Vector2 worldSize)
        {
            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

            if (sprite == null)
            {
                throw new ArgumentNullException(nameof(sprite));
            }

            Bounds bounds = sprite.bounds;
            float scaleX = bounds.size.x > 0f ? worldSize.x / bounds.size.x : 0f;
            float scaleY = bounds.size.y > 0f ? worldSize.y / bounds.size.y : 0f;
            var scale = new Vector3(scaleX, scaleY, 1f);

            Vector3 pivotOffset = Vector3.Scale(bounds.center, scale);
            var position = new Vector3(worldCenter.x - pivotOffset.x, worldCenter.y - pivotOffset.y, worldCenter.z);

            target.SetPositionAndRotation(position, Quaternion.identity);
            target.localScale = scale;
        }
    }
}
