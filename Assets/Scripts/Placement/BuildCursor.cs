using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Wreckyard.Core;

namespace Wreckyard.Gameplay
{
    // Lets one player move, rotate and place the item they picked.
    public class BuildCursor : MonoBehaviour
    {
        [SerializeField] private CursorSettings config;

        private GridBehaviour grid;
        private GridOccupancyBehaviour occupancyBehaviour;
        private ICursorControls controls;
        private int playerIndex;

        private ItemDefinition heldItem;
        private Footprint footprint;
        private int turns;

        public event Action PlacementFailed;

        public Vector2Int Cell { get; private set; }

        public CursorSettings Config => config;

        public GridModel Model => grid.Model;

        public ItemDefinition HeldItem => heldItem;

        // True while the player still has an item to place.
        public bool IsReady => heldItem != null;

        // The rotation after the item's own "can rotate" rule.
        public int Rotation => heldItem.GetAllowedRotation(turns);

        public bool CanPlace => occupancyBehaviour.Occupancy.CheckPlacement(footprint, Cell, Rotation) == PlacementResult.Ok;

        private void OnEnable()
        {
            grid = FindFirstObjectByType<GridBehaviour>();
            occupancyBehaviour = FindFirstObjectByType<GridOccupancyBehaviour>();
            ItemPile pile = FindFirstObjectByType<ItemPile>();

            controls = GetComponent<ICursorControls>();
            playerIndex = GetComponent<PlayerInput>().playerIndex;

            heldItem = pile.GetClaim(playerIndex);
            if (heldItem != null)
            {
                heldItem.TryCreateFootprint(out footprint);
            }

            turns = 0;
            Cell = new Vector2Int(Model.Columns / 2, Model.Rows / 2);
        }

        private void Update()
        {
            // A player who joined after the pick phase has nothing to place.
            if (heldItem == null)
            {
                return;
            }

            CursorCommand command = controls.GetCommand();

            if (command.HasPointer)
            {
                Cell = Model.WorldToCell(command.PointerWorld);
            }

            Cell += command.MoveStep;
            Cell = new Vector2Int(
                Mathf.Clamp(Cell.x, 0, Model.Columns - 1),
                Mathf.Clamp(Cell.y, 0, Model.Rows - 1));

            turns += command.RotateDirection;

            if (command.PlaceRequested)
            {
                Place();
            }
        }

        private void Place()
        {
            GridOccupancy occupancy = occupancyBehaviour.Occupancy;

            PlacementResult result = occupancy.TryPlace(footprint, Cell, Rotation, playerIndex, heldItem.Id, out _);
            if (result != PlacementResult.Ok)
            {
                PlacementFailed?.Invoke();
                return;
            }

            // Placed. This player is done until the next round.
            heldItem = null;
            enabled = false;
        }
    }
}