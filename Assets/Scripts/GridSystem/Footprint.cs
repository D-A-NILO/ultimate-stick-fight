using System;
using System.Collections.Generic;
using UnityEngine;

namespace Wreckyard.Core
{
    // The cells an item covers, as offsets from its anchor cell.
    public class Footprint
    {
        private readonly List<Vector2Int> offsets = new List<Vector2Int>();

        public Footprint(IEnumerable<Vector2Int> cells)
        {
            foreach (Vector2Int offset in cells)
            {
                // The rectangles in an ItemDefinition may overlap, so skip cells already added.
                if (!offsets.Contains(offset))
                {
                    offsets.Add(offset);
                }
            }

            if (offsets.Count == 0)
            {
                throw new ArgumentException("A footprint needs at least one cell.");
            }
        }

        // Fills results with the grid cells covered when the anchor sits on the given cell.
        public void GetCells(Vector2Int anchor, int rotation, List<Vector2Int> results)
        {
            results.Clear();
            int steps = NormalizeRotation(rotation);
            foreach (Vector2Int offset in offsets)
            {
                results.Add(anchor + Rotate(offset, steps));
            }
        }

        // Any number of quarter turns, as 0 to 3. +1 is 90 degrees counter-clockwise.
        public static int NormalizeRotation(int rotation)
        {
            return ((rotation % 4) + 4) % 4;
        }

        private static Vector2Int Rotate(Vector2Int offset, int steps)
        {
            switch (steps)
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
    }
}
