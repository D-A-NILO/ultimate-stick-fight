using System;
using System.Collections.Generic;
using UnityEngine;

namespace Wreckyard.Core
{
    [Serializable]
    public class Footprint
    {
        public const int RotationSteps = 4;

        [SerializeField] private List<Vector2Int> offsets = new List<Vector2Int>();

        public Footprint(IEnumerable<Vector2Int> offsets)
        {
            if (offsets == null)
            {
                throw new ArgumentNullException(nameof(offsets));
            }

            foreach (Vector2Int offset in offsets)
            {
                if (!this.offsets.Contains(offset))
                {
                    this.offsets.Add(offset);
                }
            }

            if (this.offsets.Count == 0)
            {
                throw new ArgumentException("A footprint needs at least one cell.", nameof(offsets));
            }
        }

        public IReadOnlyList<Vector2Int> Offsets => offsets;

        /// <summary>Number of offsets.</summary>
        public int CellCount => offsets == null ? 0 : offsets.Count;

        public static Footprint Rectangle(int width, int height)
        {
            return Rectangle(Vector2Int.zero, width, height);
        }

        public static Footprint Rectangle(Vector2Int min, int width, int height)
        {
            if (width < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(width), width, "Width must be at least 1.");
            }

            if (height < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(height), height, "Height must be at least 1.");
            }

            var cells = new List<Vector2Int>(width * height);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    cells.Add(min + new Vector2Int(x, y));
                }
            }

            return new Footprint(cells);
        }

        public void GetCells(Vector2Int anchor, int rotation, List<Vector2Int> results)
        {
            results.Clear();
            if (offsets == null)
            {
                return;
            }

            int steps = NormalizeRotation(rotation);
            foreach (Vector2Int offset in offsets)
            {
                Vector2Int cell = anchor + Rotate(offset, steps);
                if (!results.Contains(cell))
                {
                    results.Add(cell);
                }
            }
        }

        public static Vector2Int Rotate(Vector2Int offset, int rotation)
        {
            switch (NormalizeRotation(rotation))
            {
                case 1:
                    return new Vector2Int(-offset.y, offset.x);
                case 2:
                    return new Vector2Int(-offset.x, -offset.y);
                case 3:
                    return new Vector2Int(offset.y, -offset.x);
                default:
                    return offset;
            }
        }

        public static int NormalizeRotation(int rotation)
        {
            return ((rotation % RotationSteps) + RotationSteps) % RotationSteps;
        }
    }
}
