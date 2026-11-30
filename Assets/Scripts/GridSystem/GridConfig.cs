using System;
using UnityEngine;

namespace Wreckyard.Core
{
    [CreateAssetMenu(menuName = "Wreckyard/Grid Config", fileName = "GridConfig")]
    public class GridConfig : ScriptableObject
    {
        public const int MinCellCount = 1;
        public const float MinCellSize = 0.1f;

        [SerializeField, Min(MinCellCount)] private int columns = 35;
        [SerializeField, Min(MinCellCount)] private int rows = 19;
        [SerializeField, Min(MinCellSize)] private float cellSize = 1f;

        public event Action Changed;

        public int Columns => columns;

        public int Rows => rows;

        public float CellSize => cellSize;

        private void OnValidate()
        {
            columns = Mathf.Max(MinCellCount, columns);
            rows = Mathf.Max(MinCellCount, rows);
            cellSize = Mathf.Max(MinCellSize, cellSize);
            Changed?.Invoke();
        }
    }
}
