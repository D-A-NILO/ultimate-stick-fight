using UnityEngine;

namespace Wreckyard.Core
{
    // Draws the grid lines and border in Play mode. (In the Scene view, GridGizmoDrawer shows them instead.)
    [RequireComponent(typeof(GridBehaviour))]
    [DisallowMultipleComponent]
    public class GridLineRenderer : MonoBehaviour
    {
        [SerializeField] private GridLinesConfig config;

        private GridBehaviour grid;
        private Transform container;

        // The lines are redrawn when the grid changes. Edits to the line config are picked up on the next redraw.
        private void OnEnable()
        {
            grid = GetComponent<GridBehaviour>();
            grid.Resized += HandleGridResized;
            Rebuild();
        }

        private void OnDisable()
        {
            grid.Resized -= HandleGridResized;
            RemoveLines();
        }

        private void HandleGridResized(GridModel model)
        {
            Rebuild();
        }

        private void Rebuild()
        {
            RemoveLines();

            GridModel model = grid.Model;
            if (model == null)
            {
                return;
            }

            if (config == null || config.LineSprite == null)
            {
                Debug.LogWarning($"{nameof(GridLineRenderer)} on '{name}' needs a {nameof(GridLinesConfig)} with a line sprite.", this);
                return;
            }

            container = new GameObject("Grid Lines").transform;
            Vector3 origin = model.Origin;
            float width = model.WorldSize.x;
            float height = model.WorldSize.y;

            float line = config.LineThickness;
            if (line > 0f)
            {
                for (int column = 1; column < model.Columns; column++)
                {
                    AddLine(origin + new Vector3(column, height * 0.5f), new Vector2(line, height), config.LineColor);
                }

                for (int row = 1; row < model.Rows; row++)
                {
                    AddLine(origin + new Vector3(width * 0.5f, row), new Vector2(width, line), config.LineColor);
                }
            }

            float border = config.BorderThickness;
            if (border > 0f)
            {
                // Bottom, top, left, right. Each side is one border thickness longer so the corners are filled.
                AddLine(origin + new Vector3(width * 0.5f, 0f), new Vector2(width + border, border), config.BorderColor);
                AddLine(origin + new Vector3(width * 0.5f, height), new Vector2(width + border, border), config.BorderColor);
                AddLine(origin + new Vector3(0f, height * 0.5f), new Vector2(border, height + border), config.BorderColor);
                AddLine(origin + new Vector3(width, height * 0.5f), new Vector2(border, height + border), config.BorderColor);
            }
        }

        private void AddLine(Vector3 center, Vector2 size, Color color)
        {
            SpriteRenderer line = new GameObject("Line").AddComponent<SpriteRenderer>();
            line.transform.SetParent(container, false);
            line.sprite = config.LineSprite;
            line.color = color;
            line.sortingOrder = config.SortingOrder;
            SpriteSizing.SetWorldSize(line.transform, config.LineSprite, center, size);
        }

        private void RemoveLines()
        {
            if (container != null)
            {
                Destroy(container.gameObject);
            }

            container = null;
        }
    }
}
