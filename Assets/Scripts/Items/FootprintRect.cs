using System;
using UnityEngine;

namespace Wreckyard.Core
{
    [Serializable]
    public struct FootprintRect
    {
        public const int MinSide = 1;

        [SerializeField] private Vector2Int min;
        [SerializeField] private Vector2Int size;

        public FootprintRect(Vector2Int min, Vector2Int size)
        {
            this.min = min;
            this.size = ClampSize(size);
        }

        public Vector2Int Min => min;

        public Vector2Int Size => size;

        public static Vector2Int ClampSize(Vector2Int size)
        {
            return new Vector2Int(Mathf.Max(MinSide, size.x), Mathf.Max(MinSide, size.y));
        }
    }
}
