using UnityEngine;

namespace Wreckyard.Core
{
    public sealed class GridModel
    {
        public GridModel(int columns, int rows, float cellSize, Vector3 origin)
        {
            Columns = Mathf.Max(GridConfig.MinCellCount, columns);
            Rows = Mathf.Max(GridConfig.MinCellCount, rows);
            CellSize = Mathf.Max(GridConfig.MinCellSize, cellSize);
            Origin = origin;
        }

        public int Columns { get; }

        public int Rows { get; }

        public float CellSize { get; }

        public Vector3 Origin { get; }

        public Vector2 WorldSize => new Vector2(Columns * CellSize, Rows * CellSize);

        public bool IsInBounds(Vector2Int cell)
        {
            return cell.x >= 0 && cell.x < Columns && cell.y >= 0 && cell.y < Rows;
        }

        public Vector3 CellToWorldCorner(Vector2Int cell)
        {
            return new Vector3(Origin.x + cell.x * CellSize, Origin.y + cell.y * CellSize, Origin.z);
        }

        public Vector3 CellToWorldCenter(Vector2Int cell)
        {
            float halfCell = CellSize * 0.5f;
            return CellToWorldCorner(cell) + new Vector3(halfCell, halfCell, 0f);
        }

        public Vector2Int WorldToCell(Vector3 worldPoint)
        {
            return new Vector2Int(
                Mathf.FloorToInt((worldPoint.x - Origin.x) / CellSize),
                Mathf.FloorToInt((worldPoint.y - Origin.y) / CellSize));
        }

        public Vector3 SnapToCellCenter(Vector3 worldPoint)
        {
            return CellToWorldCenter(WorldToCell(worldPoint));
        }
    }
}
