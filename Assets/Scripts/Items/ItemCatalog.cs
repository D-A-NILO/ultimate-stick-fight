using System;
using System.Collections.Generic;
using UnityEngine;

namespace Wreckyard.Core
{
    [CreateAssetMenu(menuName = "Wreckyard/Item Catalog", fileName = "ItemCatalog")]
    public class ItemCatalog : ScriptableObject
    {
        [SerializeField] private List<ItemDefinition> items = new List<ItemDefinition>();

        public IReadOnlyList<ItemDefinition> Items => items;

        public int Count => items.Count;

        public bool TryGet(string id, out ItemDefinition definition)
        {
            definition = null;
            if (string.IsNullOrEmpty(id))
            {
                return false;
            }

            foreach (ItemDefinition candidate in items)
            {
                if (candidate != null && string.Equals(candidate.Id, id, StringComparison.Ordinal))
                {
                    definition = candidate;
                    return true;
                }
            }

            return false;
        }

        private void OnValidate()
        {
            var seenAssets = new HashSet<ItemDefinition>();
            var firstSlotById = new Dictionary<string, int>(StringComparer.Ordinal);

            for (int slot = 0; slot < items.Count; slot++)
            {
                ItemDefinition definition = items[slot];
                if (definition == null)
                {
                    Debug.LogWarning($"{nameof(ItemCatalog)} '{name}': slot {slot} is empty.", this);
                    continue;
                }

                if (!seenAssets.Add(definition))
                {
                    Debug.LogWarning($"{nameof(ItemCatalog)} '{name}': '{definition.name}' is listed more than once (slot {slot}).", this);
                    continue;
                }

                if (string.IsNullOrWhiteSpace(definition.Id))
                {
                    Debug.LogWarning($"{nameof(ItemCatalog)} '{name}': '{definition.name}' (slot {slot}) has an empty id.", this);
                    continue;
                }

                if (firstSlotById.TryGetValue(definition.Id, out int firstSlot))
                {
                    Debug.LogWarning(
                        $"{nameof(ItemCatalog)} '{name}': id '{definition.Id}' is used by '{items[firstSlot].name}' (slot {firstSlot})" +
                        $" and '{definition.name}' (slot {slot}). Lookups return the first one.", this);
                    continue;
                }

                firstSlotById.Add(definition.Id, slot);
            }
        }
    }
}
