using UnityEngine;

namespace Wreckyard.Core
{
    // The grid's size and position. Every cell is 1 world unit, the size the item prefabs are built at.
    public sealed class GridModel
    {
        public GridModel(int columns, int rows, Vector3 origin)
        {
            Columns = columns;
            Rows = rows;
            Origin = origin;
        }

        public int Columns { get; }

        public int Rows { get; }

        public Vector3 Origin { get; }

        public Vector2 WorldSize => new Vector2(Columns, Rows);

        public bool IsInBounds(Vector2Int cell)
        {
            return cell.x >= 0 && cell.x < Columns && cell.y >= 0 && cell.y < Rows;
        }

        public Vector3 CellToWorldCorner(Vector2Int cell)
        {
            return Origin + new Vector3(cell.x, cell.y, 0f);
        }

        public Vector3 CellToWorldCenter(Vector2Int cell)
        {
            return CellToWorldCorner(cell) + new Vector3(0.5f, 0.5f, 0f);
        }

        public Vector2Int WorldToCell(Vector3 worldPoint)
        {
            return new Vector2Int(
                Mathf.FloorToInt(worldPoint.x - Origin.x),
                Mathf.FloorToInt(worldPoint.y - Origin.y));
        }

        public Vector3 SnapToCellCenter(Vector3 worldPoint)
        {
            return CellToWorldCenter(WorldToCell(worldPoint));
        }
    }
}
