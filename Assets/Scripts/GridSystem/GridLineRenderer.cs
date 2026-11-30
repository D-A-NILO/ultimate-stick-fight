using System.Collections.Generic;
using UnityEngine;

namespace Wreckyard.Core
{
    [RequireComponent(typeof(GridBehaviour))]
    [DisallowMultipleComponent]
    public class GridLineRenderer : MonoBehaviour
    {
        private const string ContainerName = "Grid Lines";

        [SerializeField] private GridLinesConfig config;

        private readonly List<SpriteRenderer> renderers = new List<SpriteRenderer>();
        private GridBehaviour grid;
        private GridLinesConfig subscribedConfig;
        private Transform container;
        private bool rebuildRequested;

        private void OnEnable()
        {
            grid = GetComponent<GridBehaviour>();
            grid.Resized += HandleGridResized;
            SubscribeToConfig(config);
            Rebuild();
        }

        private void OnDisable()
        {
            if (grid is not null)
            {
                grid.Resized -= HandleGridResized;
            }

            SubscribeToConfig(null);
            rebuildRequested = false;

            if (container != null)
            {
                Destroy(container.gameObject);
            }

            container = null;
            renderers.Clear();
        }

        private void OnValidate()
        {
            if (!Application.isPlaying || !isActiveAndEnabled)
            {
                return;
            }

            if (config != subscribedConfig)
            {
                SubscribeToConfig(config);
            }

            rebuildRequested = true;
        }

        private void LateUpdate()
        {
            if (rebuildRequested)
            {
                Rebuild();
            }
        }

        private void HandleGridResized(GridModel model)
        {
            rebuildRequested = true;
        }

        private void HandleConfigChanged()
        {
            rebuildRequested = true;
        }

        private void Rebuild()
        {
            rebuildRequested = false;

            if (config == null || config.LineSprite == null)
            {
                Debug.LogWarning($"{nameof(GridLineRenderer)} on '{name}' needs a {nameof(GridLinesConfig)} with a line sprite.", this);
                HideFrom(0);
                return;
            }

            GridModel model = grid != null ? grid.Model : null;
            if (model == null)
            {
                HideFrom(0);
                return;
            }

            Vector3 origin = model.Origin;
            float width = model.WorldSize.x;
            float height = model.WorldSize.y;
            float lineThickness = config.LineThickness;
            float borderThickness = config.BorderThickness;
            bool showLines = lineThickness > 0f;
            bool showBorder = borderThickness > 0f;
            int index = 0;

            for (int column = 1; column < model.Columns; column++)
            {
                var lineCenter = new Vector3(origin.x + column * model.CellSize, origin.y + height * 0.5f, origin.z);
                Draw(index++, lineCenter, new Vector2(lineThickness, height), config.LineColor, showLines);
            }

            for (int row = 1; row < model.Rows; row++)
            {
                var lineCenter = new Vector3(origin.x + width * 0.5f, origin.y + row * model.CellSize, origin.z);
                Draw(index++, lineCenter, new Vector2(width, lineThickness), config.LineColor, showLines);
            }

            var horizontalBorder = new Vector2(width + borderThickness, borderThickness);
            var verticalBorder = new Vector2(borderThickness, height + borderThickness);
            Draw(index++, origin + new Vector3(width * 0.5f, 0f, 0f), horizontalBorder, config.BorderColor, showBorder);
            Draw(index++, origin + new Vector3(width * 0.5f, height, 0f), horizontalBorder, config.BorderColor, showBorder);
            Draw(index++, origin + new Vector3(0f, height * 0.5f, 0f), verticalBorder, config.BorderColor, showBorder);
            Draw(index++, origin + new Vector3(width, height * 0.5f, 0f), verticalBorder, config.BorderColor, showBorder);

            HideFrom(index);
        }

        private void Draw(int index, Vector3 center, Vector2 size, Color color, bool visible)
        {
            SpriteRenderer line = GetOrCreateRenderer(index);
            line.enabled = visible;
            if (!visible)
            {
                return;
            }

            line.sprite = config.LineSprite;
            line.color = color;
            line.sortingOrder = config.SortingOrder;
            SpriteSizing.SetWorldSize(line.transform, config.LineSprite, center, size);
        }

        private void HideFrom(int firstIndex)
        {
            for (int i = firstIndex; i < renderers.Count; i++)
            {
                if (renderers[i] != null)
                {
                    renderers[i].enabled = false;
                }
            }
        }

        private SpriteRenderer GetOrCreateRenderer(int index)
        {
            if (container == null)
            {
                renderers.Clear();
                container = new GameObject(ContainerName).transform;
            }

            while (renderers.Count <= index)
            {
                var lineObject = new GameObject($"Line {renderers.Count}");
                lineObject.transform.SetParent(container, false);
                renderers.Add(lineObject.AddComponent<SpriteRenderer>());
            }

            return renderers[index];
        }

        private void SubscribeToConfig(GridLinesConfig target)
        {
            if (subscribedConfig is not null)
            {
                subscribedConfig.Changed -= HandleConfigChanged;
            }

            subscribedConfig = target;

            if (subscribedConfig is not null)
            {
                subscribedConfig.Changed += HandleConfigChanged;
            }
        }
    }
}
