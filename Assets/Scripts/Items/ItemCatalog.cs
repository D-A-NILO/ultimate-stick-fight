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
            definition = items.Find(item => item != null && item.Id == id);
            return definition != null;
        }

        // Warns about an empty slot (the pile could pick it) and two items sharing an id (the spawner would
        // always find the first one).
        private void OnValidate()
        {
            var ids = new HashSet<string>();
            foreach (ItemDefinition item in items)
            {
                if (item == null)
                {
                    Debug.LogWarning($"{nameof(ItemCatalog)} '{name}' has an empty slot.", this);
                }
                else if (!ids.Add(item.Id))
                {
                    Debug.LogWarning($"{nameof(ItemCatalog)} '{name}': the id '{item.Id}' is used more than once.", this);
                }
            }
        }
    }
}
