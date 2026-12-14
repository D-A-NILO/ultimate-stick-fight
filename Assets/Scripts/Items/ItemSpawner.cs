using System.Collections.Generic;
using UnityEngine;
using Wreckyard.Core;

namespace Wreckyard.Gameplay
{
    // Creates the visual for every item placed on the grid and destroys it when the item is removed.
    [DisallowMultipleComponent]
    public class ItemSpawner : MonoBehaviour
    {
        [SerializeField] private GridBehaviour grid;
        [SerializeField] private GridOccupancyBehaviour occupancyBehaviour;
        [SerializeField] private ItemCatalog catalog;
        [SerializeField] private CursorSettings cursorSettings;

        // One spawned visual and the placed item it shows.
        private class Visual
        {
            public PlacedItem Item;
            public Transform Root;
        }

        private readonly Dictionary<int, Visual> visuals = new Dictionary<int, Visual>();
        private GridBehaviour subscribedGrid;
        private GridOccupancy occupancy;
        private Transform parent;

        private void OnEnable()
        {
            // Remember which grid we subscribed to, so OnDisable unsubscribes from that one even if the
            // Grid field was changed in the Inspector meanwhile.
            subscribedGrid = grid;
            subscribedGrid.Resized += HandleGridResized;
        }

        private void OnDisable()
        {
            if (subscribedGrid != null)
            {
                subscribedGrid.Resized -= HandleGridResized;
                subscribedGrid = null;
            }

            if (occupancy != null)
            {
                occupancy.ItemPlaced -= Spawn;
                occupancy.ItemRemoved -= HandleItemRemoved;
                occupancy = null;
            }

            foreach (Visual visual in visuals.Values)
            {
                if (visual.Root != null)
                {
                    Destroy(visual.Root.gameObject);
                }
            }

            visuals.Clear();

            if (parent != null)
            {
                Destroy(parent.gameObject);
            }

            parent = null;
        }

        private void Update()
        {
            // The occupancy is created on the grid's first frame, so start listening as soon as it exists.
            if (occupancy == null && occupancyBehaviour.Occupancy != null)
            {
                occupancy = occupancyBehaviour.Occupancy;
                occupancy.ItemPlaced += Spawn;
                occupancy.ItemRemoved += HandleItemRemoved;

                // Show anything that was placed before we started listening.
                foreach (PlacedItem item in occupancy.Items)
                {
                    Spawn(item);
                }
            }
        }

        private void HandleItemRemoved(PlacedItem item, RemovalReason reason)
        {
            if (visuals.TryGetValue(item.Id, out Visual visual))
            {
                visuals.Remove(item.Id);
                if (visual.Root != null)
                {
                    Destroy(visual.Root.gameObject);
                }
            }
        }

        // Keeps every visual on its cells when the grid moves.
        private void HandleGridResized(GridModel model)
        {
            foreach (Visual visual in visuals.Values)
            {
                if (visual.Root != null)
                {
                    PlaceOnGrid(visual.Root, visual.Item, model);
                }
            }
        }

        private void Spawn(PlacedItem item)
        {
            if (visuals.ContainsKey(item.Id)
                || !catalog.TryGet(item.DefinitionId, out ItemDefinition definition)
                || definition.Prefab == null)
            {
                return;
            }

            if (parent == null)
            {
                parent = new GameObject("Placed Items").transform;
            }

            GameObject instance = Instantiate(definition.Prefab, parent);
            string label = string.IsNullOrEmpty(definition.DisplayName) ? definition.Id : definition.DisplayName;
            instance.name = $"{label} #{item.Id}";
            // The occupancy's model is this frame's grid (see the execution order on GridOccupancyBehaviour).
            PlaceOnGrid(instance.transform, item, occupancy.Model);

            Color ownerColor = cursorSettings.GetPlayerColor(item.OwnerIndex);
            ownerColor.a = 1f;
            foreach (SpriteRenderer sprite in instance.GetComponentsInChildren<SpriteRenderer>())
            {
                sprite.color = ownerColor;
            }

            visuals.Add(item.Id, new Visual { Item = item, Root = instance.transform });
        }

        private static void PlaceOnGrid(Transform root, PlacedItem item, GridModel model)
        {
            root.SetPositionAndRotation(model.CellToWorldCenter(item.Anchor), Quaternion.Euler(0f, 0f, 90f * item.Rotation));
        }
    }
}
