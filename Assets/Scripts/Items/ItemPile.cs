using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Wreckyard.Core;

namespace Wreckyard.Gameplay
{
    public class ItemPile : MonoBehaviour
    {
        [SerializeField] private GridBehaviour grid;
        [SerializeField] private ItemCatalog catalog;
        [SerializeField] private Transform[] spawnPoints;

        [SerializeField] private GameObject itemBox;

        // One item lying in the pile.
        private class Slot
        {
            public ItemDefinition Definition;
            public GameObject Visual;
        }

        private List<Slot> slots = new List<Slot>();
        private Dictionary<int, ItemDefinition> claims = new Dictionary<int, ItemDefinition>();

        // Raised when every player has taken an item.
        public event System.Action AllPicked;

        // Use this in Play mode only.
        [ContextMenu("New Pile")]
        public void NewPile()
        {
            RemoveItems();
            claims.Clear();
            itemBox.SetActive(true);

            foreach (Transform spawnPoint in spawnPoints)
            {
                // Duplicates are allowed, so every spot gets a fresh random item.
                ItemDefinition definition = catalog.Items[Random.Range(0, catalog.Count)];

                GameObject visual = Instantiate(definition.Prefab, spawnPoint.position, spawnPoint.rotation, spawnPoint);
                visual.transform.localScale = Vector3.one * grid.Model.CellSize;

                slots.Add(new Slot { Definition = definition, Visual = visual });
            }
        }

        // Called by a player's pointer when they press the pick button.
        public void TryPick(int playerIndex, Vector3 worldPoint)
        {
            // One item per player.
            if (claims.ContainsKey(playerIndex))
            {
                return;
            }

            Collider2D hit = Physics2D.OverlapPoint(worldPoint);
            if (hit == null)
            {
                return;
            }

            // Which item in the pile is under the pointer?
            Slot picked = slots.Find(slot => hit.transform.IsChildOf(slot.Visual.transform));
            if (picked == null)
            {
                return;
            }

            // The item leaves the pile and belongs to this player.
            claims.Add(playerIndex, picked.Definition);
            slots.Remove(picked);
            Destroy(picked.Visual);

            if (claims.Count >= PlayerInput.all.Count)
            {
                // Everyone has picked, so anything left in the pile disappears.
                RemoveItems();
                AllPicked?.Invoke();
            }
        }

        public ItemDefinition GetClaim(int playerIndex)
        {
            claims.TryGetValue(playerIndex, out ItemDefinition definition);
            return definition;
        }

        private void RemoveItems()
        {
            foreach (Slot slot in slots)
            {
                Destroy(slot.Visual);
            }
            itemBox.SetActive(false);
            slots.Clear();
        }
    }
}