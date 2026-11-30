using System.Collections.Generic;
using UnityEngine;

namespace Wreckyard.Core
{
    [CreateAssetMenu(menuName = "Wreckyard/Item Definition", fileName = "ItemDefinition")]
    public class ItemDefinition : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [SerializeField] private ItemCategory category;
        [SerializeField] private List<FootprintRect> footprint = new List<FootprintRect>
        {
            new FootprintRect(Vector2Int.zero, Vector2Int.one)
        };
        [SerializeField] private bool canRotate = true;
        [SerializeField] private GameObject prefab;

        private readonly List<Vector2Int> cellBuffer = new List<Vector2Int>();

        public string Id => id;

        public string DisplayName => displayName;

        public ItemCategory Category => category;

        public IReadOnlyList<FootprintRect> FootprintRects => footprint;

        public bool CanRotate => canRotate;

        public GameObject Prefab => prefab;

        public bool TryCreateFootprint(out Footprint result)
        {
            cellBuffer.Clear();
            foreach (FootprintRect rect in footprint)
            {
                Vector2Int size = FootprintRect.ClampSize(rect.Size);
                for (int y = 0; y < size.y; y++)
                {
                    for (int x = 0; x < size.x; x++)
                    {
                        cellBuffer.Add(rect.Min + new Vector2Int(x, y));
                    }
                }
            }

            result = cellBuffer.Count == 0 ? null : new Footprint(cellBuffer);
            return result != null;
        }

        public int GetAllowedRotation(int requested)
        {
            return canRotate ? Footprint.NormalizeRotation(requested) : 0;
        }

        private void OnValidate()
        {
            for (int i = 0; i < footprint.Count; i++)
            {
                FootprintRect rect = footprint[i];
                if (rect.Size != FootprintRect.ClampSize(rect.Size))
                {
                    footprint[i] = new FootprintRect(rect.Min, rect.Size);
                }
            }

            if (string.IsNullOrWhiteSpace(id))
            {
                Debug.LogWarning($"{nameof(ItemDefinition)} '{name}' has an empty id.", this);
            }

            if (prefab == null)
            {
                Debug.LogWarning($"{nameof(ItemDefinition)} '{name}' has no prefab.", this);
            }

            if (footprint.Count == 0)
            {
                Debug.LogWarning($"{nameof(ItemDefinition)} '{name}' has a footprint with no cells.", this);
            }
        }
    }
}
