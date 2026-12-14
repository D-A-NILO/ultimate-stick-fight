using UnityEngine;

namespace Wreckyard.Core
{
    // Draws the grid in the Scene view, so it can be seen while editing. (GridLineRenderer draws it in Play mode.)
    [RequireComponent(typeof(GridBehaviour))]
    public class GridGizmoDrawer : MonoBehaviour
    {
        [SerializeField] private bool showGrid = true;
        [SerializeField] private Color lineColor = Color.white;

        private GridBehaviour grid;

        private void OnDrawGizmos()
        {
            if (!showGrid)
            {
                return;
            }

            if (grid == null)
            {
                grid = GetComponent<GridBehaviour>();
            }

            GridModel model = grid.Model;
            if (model == null)
            {
                return;
            }

            Vector3 up = Vector3.up * model.Rows;
            Vector3 right = Vector3.right * model.Columns;

            // Lines 0 and Columns (and 0 and Rows) are the border.
            Gizmos.color = lineColor;
            for (int column = 0; column <= model.Columns; column++)
            {
                Vector3 bottom = model.CellToWorldCorner(new Vector2Int(column, 0));
                Gizmos.DrawLine(bottom, bottom + up);
            }

            for (int row = 0; row <= model.Rows; row++)
            {
                Vector3 left = model.CellToWorldCorner(new Vector2Int(0, row));
                Gizmos.DrawLine(left, left + right);
            }
        }
    }
}
