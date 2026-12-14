using System;
using System.Collections.Generic;
using UnityEngine;

namespace Wreckyard.Core
{
    // What is in each grid cell and whether an item can be placed. Data is keyed by (column, row), so a grid
    // resize keeps everything that still fits.
    public sealed class GridOccupancy
    {
        private readonly HashSet<Vector2Int> permanentCells = new HashSet<Vector2Int>();
        private readonly HashSet<Vector2Int> spawnPoints = new HashSet<Vector2Int>();
        private readonly Dictionary<int, PlacedItem> items = new Dictionary<int, PlacedItem>();
        private readonly Dictionary<Vector2Int, int> itemIdByCell = new Dictionary<Vector2Int, int>();
        private readonly List<Vector2Int> cellBuffer = new List<Vector2Int>();
        private int nextItemId = 1;

        public GridOccupancy(GridModel model, int spawnZoneRadius)
        {
            Model = model;
            SpawnZoneRadius = spawnZoneRadius;
        }

        public event Action<PlacedItem> ItemPlaced;

        public event Action<PlacedItem, RemovalReason> ItemRemoved;

        public event Action<Vector2Int, RemovalReason> PermanentCellRemoved;

        public event Action<Vector2Int, RemovalReason> SpawnPointRemoved;

        public GridModel Model { get; private set; }

        // Cells protected around each spawn point in every direction (a square).
        public int SpawnZoneRadius { get; set; }

        public IReadOnlyCollection<Vector2Int> PermanentCells => permanentCells;

        public IReadOnlyCollection<Vector2Int> SpawnPoints => spawnPoints;

        public int ItemCount => items.Count;

        public IReadOnlyCollection<PlacedItem> Items => items.Values;

        public void ApplyModel(GridModel model)
        {
            Model = model;


            foreach (PlacedItem item in new List<PlacedItem>(items.Values))
            {
                if (!AllInBounds(item.Cells))
                {
                    RemoveItem(item.Id, RemovalReason.Resized);
                }
            }

            foreach (Vector2Int cell in new List<Vector2Int>(permanentCells))
            {
                if (!model.IsInBounds(cell))
                {
                    permanentCells.Remove(cell);
                    PermanentCellRemoved?.Invoke(cell, RemovalReason.Resized);
                }
            }

            foreach (Vector2Int cell in new List<Vector2Int>(spawnPoints))
            {
                if (!model.IsInBounds(cell))
                {
                    spawnPoints.Remove(cell);
                    SpawnPointRemoved?.Invoke(cell, RemovalReason.Resized);
                }
            }
        }

        public bool MarkPermanent(Vector2Int cell)
        {
            if (!Model.IsInBounds(cell) || itemIdByCell.ContainsKey(cell) || spawnPoints.Contains(cell))
            {
                return false;
            }

            return permanentCells.Add(cell);
        }

        public bool UnmarkPermanent(Vector2Int cell)
        {
            if (!permanentCells.Remove(cell))
            {
                return false;
            }

            PermanentCellRemoved?.Invoke(cell, RemovalReason.Direct);
            return true;
        }

        public bool IsPermanent(Vector2Int cell)
        {
            return permanentCells.Contains(cell);
        }

        public bool AddSpawnPoint(Vector2Int cell)
        {
            if (!Model.IsInBounds(cell) || permanentCells.Contains(cell) || itemIdByCell.ContainsKey(cell))
            {
                return false;
            }

            return spawnPoints.Add(cell);
        }

        public bool RemoveSpawnPoint(Vector2Int cell)
        {
            if (!spawnPoints.Remove(cell))
            {
                return false;
            }

            SpawnPointRemoved?.Invoke(cell, RemovalReason.Direct);
            return true;
        }

        public bool IsInSpawnZone(Vector2Int cell)
        {
            if (!Model.IsInBounds(cell))
            {
                return false;
            }

            foreach (Vector2Int spawn in spawnPoints)
            {
                if (Mathf.Abs(cell.x - spawn.x) <= SpawnZoneRadius && Mathf.Abs(cell.y - spawn.y) <= SpawnZoneRadius)
                {
                    return true;
                }
            }

            return false;
        }

        public PlacementResult CheckPlacement(Footprint footprint, Vector2Int anchor, int rotation)
        {
            footprint.GetCells(anchor, rotation, cellBuffer);
            foreach (Vector2Int cell in cellBuffer)
            {
                if (!Model.IsInBounds(cell)) return PlacementResult.OutOfBounds;
                if (itemIdByCell.ContainsKey(cell)) return PlacementResult.BlockedByPlaced;
                if (permanentCells.Contains(cell)) return PlacementResult.BlockedByPermanent;
                if (IsInSpawnZone(cell)) return PlacementResult.InSpawnZone;
            }

            return PlacementResult.Ok;
        }

        public PlacementResult TryPlace(Footprint footprint, Vector2Int anchor, int rotation, int ownerIndex, string definitionId)
        {
            PlacementResult result = CheckPlacement(footprint, anchor, rotation);
            if (result != PlacementResult.Ok)
            {
                return result;
            }

            int itemId = nextItemId++;
            var item = new PlacedItem(itemId, ownerIndex, anchor, Footprint.NormalizeRotation(rotation), cellBuffer.ToArray(), definitionId);
            items.Add(itemId, item);
            foreach (Vector2Int cell in item.Cells)
            {
                itemIdByCell.Add(cell, itemId);
            }

            ItemPlaced?.Invoke(item);
            return result;
        }

        public bool Remove(int itemId)
        {
            return RemoveItem(itemId, RemovalReason.Direct);
        }

        public bool TryGetItem(int itemId, out PlacedItem item)
        {
            return items.TryGetValue(itemId, out item);
        }

        public IReadOnlyList<int> Bomb(Vector2Int centerCell, Vector2Int size)
        {
            var removedIds = new List<int>();
            if (!Model.IsInBounds(centerCell))
            {
                return removedIds;
            }

            int width = Mathf.Max(1, size.x);
            int height = Mathf.Max(1, size.y);
            Vector2Int min = centerCell - new Vector2Int((width - 1) / 2, (height - 1) / 2);

            for (int y = min.y; y < min.y + height; y++)
            {
                for (int x = min.x; x < min.x + width; x++)
                {
                    if (itemIdByCell.TryGetValue(new Vector2Int(x, y), out int itemId) && !removedIds.Contains(itemId))
                    {
                        removedIds.Add(itemId);
                    }
                }
            }

            foreach (int itemId in removedIds)
            {
                RemoveItem(itemId, RemovalReason.Bomb);
            }

            return removedIds;
        }

        public void ClearPlaced()
        {
            foreach (int itemId in new List<int>(items.Keys))
            {
                RemoveItem(itemId, RemovalReason.Cleared);
            }
        }

        private bool RemoveItem(int itemId, RemovalReason reason)
        {
            if (!items.TryGetValue(itemId, out PlacedItem item))
            {
                return false;
            }

            items.Remove(itemId);
            foreach (Vector2Int cell in item.Cells)
            {
                itemIdByCell.Remove(cell);
            }

            ItemRemoved?.Invoke(item, reason);
            return true;
        }

        private bool AllInBounds(IReadOnlyList<Vector2Int> cells)
        {
            foreach (Vector2Int cell in cells)
            {
                if (!Model.IsInBounds(cell))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
