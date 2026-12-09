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

        public string Id => id;

        public string DisplayName => displayName;

        public ItemCategory Category => category;

        public IReadOnlyList<FootprintRect> FootprintRects => footprint;

        public bool CanRotate => canRotate;

        public GameObject Prefab => prefab;

        // Turns the footprint rectangles into the list of cells the item covers. A side below 1 counts as 1
        // (a rectangle added with the Inspector's "+" button starts at 0x0).
        public Footprint CreateFootprint()
        {
            var cells = new List<Vector2Int>();
            foreach (FootprintRect rect in footprint)
            {
                for (int y = 0; y < Mathf.Max(1, rect.Size.y); y++)
                {
                    for (int x = 0; x < Mathf.Max(1, rect.Size.x); x++)
                    {
                        cells.Add(rect.Min + new Vector2Int(x, y));
                    }
                }
            }

            return new Footprint(cells);
        }

        public int GetAllowedRotation(int requested)
        {
            return canRotate ? Footprint.NormalizeRotation(requested) : 0;
        }

        private void OnValidate()
        {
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
