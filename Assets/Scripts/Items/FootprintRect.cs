using System;
using UnityEngine;

namespace Wreckyard.Core
{
    [Serializable]
    public struct FootprintRect
    {
        [SerializeField] private Vector2Int min;
        [SerializeField] private Vector2Int size;

        public FootprintRect(Vector2Int min, Vector2Int size)
        {
            this.min = min;
            this.size = size;
        }

        public Vector2Int Min => min;

        public Vector2Int Size => size;
    }
}
