using System.Collections.Generic;
using UnityEngine;
using Wreckyard.Core;

namespace Wreckyard.Gameplay
{
    [DisallowMultipleComponent]
    public class PlacementGhostView : MonoBehaviour
    {
        private const string ContainerName = "Placement Ghost";

        [SerializeField] private PlacementCursor cursor;

        private readonly List<SpriteRenderer> renderers = new List<SpriteRenderer>();
        private readonly List<Vector2Int> cellBuffer = new List<Vector2Int>();
        private Transform container;
        private bool warnedMissingSprite;

        private void OnDisable()
        {
            if (container != null)
            {
                Destroy(container.gameObject);
            }

            container = null;
            renderers.Clear();
        }

        private void LateUpdate()
        {
            int shownCount = ShowPreview();

            for (int i = shownCount; i < renderers.Count; i++)
            {
                if (renderers[i] != null)
                {
                    renderers[i].enabled = false;
                }
            }
        }

        private int ShowPreview()
        {
            PlacementCursorConfig config = cursor != null ? cursor.Config : null;
            if (config == null
                || !cursor.isActiveAndEnabled
                || !cursor.TryGetPreview(cellBuffer, out PlacementResult result)
                || !HasSprite(config))
            {
                return 0;
            }

            GridModel model = cursor.Model;
            Vector2 cellSize = Vector2.one * model.CellSize;
            Color color = result == PlacementResult.Ok ? config.GhostValidColor : config.GhostInvalidColor;

            for (int i = 0; i < cellBuffer.Count; i++)
            {
                SpriteRenderer target = GetOrCreateRenderer(i);
                target.enabled = true;
                target.sprite = config.CellSprite;
                target.color = color;
                target.sortingOrder = config.GhostSortingOrder;
                SpriteSizing.SetWorldSize(target.transform, config.CellSprite, model.CellToWorldCenter(cellBuffer[i]), cellSize);
            }

            return cellBuffer.Count;
        }

        private bool HasSprite(PlacementCursorConfig config)
        {
            if (config.CellSprite != null)
            {
                warnedMissingSprite = false;
                return true;
            }

            if (!warnedMissingSprite)
            {
                warnedMissingSprite = true;
                Debug.LogWarning($"{nameof(PlacementGhostView)} on '{name}': the {nameof(PlacementCursorConfig)} has no cell sprite.", this);
            }

            return false;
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
                var cellObject = new GameObject($"Ghost Cell {renderers.Count}");
                cellObject.transform.SetParent(container, false);
                renderers.Add(cellObject.AddComponent<SpriteRenderer>());
            }

            return renderers[index];
        }
    }
}
