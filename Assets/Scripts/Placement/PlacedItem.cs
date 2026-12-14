using System;
using System.Collections.Generic;
using UnityEngine;

namespace Wreckyard.Core
{
    // Immutable record of an item placed on the grid.
    public sealed class PlacedItem
    {
        internal PlacedItem(int id, int ownerIndex, Vector2Int anchor, int rotation, Vector2Int[] cells, string definitionId)
        {
            Id = id;
            OwnerIndex = ownerIndex;
            Anchor = anchor;
            Rotation = rotation;
            Cells = Array.AsReadOnly(cells);
            DefinitionId = definitionId;
        }

        // Unique id, never reused by the same occupancy.
        public int Id { get; }

        public int OwnerIndex { get; }

        public Vector2Int Anchor { get; }

        // Rotation step, 0 to 3.
        public int Rotation { get; }

        public IReadOnlyList<Vector2Int> Cells { get; }

        // Id of the ItemDefinition it was placed from. Look it up in an ItemCatalog.
        public string DefinitionId { get; }
    }
}
