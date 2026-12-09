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
        [SerializeField] private float stickThreshold = 0.5f;

        private GridBehaviour grid;
        private GridOccupancyBehaviour occupancyBehaviour;
        private PlayerInput playerInput;
        private Camera mainCamera;
        private readonly KeyRepeat moveRepeat = new KeyRepeat();
        private Vector2 lastMouseScreen;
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

        private void Awake()
        {
            playerInput = GetComponent<PlayerInput>();
            mainCamera = Camera.main;
        }

        private void OnEnable()
        {
            grid = FindFirstObjectByType<GridBehaviour>();
            occupancyBehaviour = FindFirstObjectByType<GridOccupancyBehaviour>();
            ItemPile pile = FindFirstObjectByType<ItemPile>();

            playerIndex = playerInput.playerIndex;

            heldItem = pile.GetClaim(playerIndex);
            if (heldItem != null)
            {
                footprint = heldItem.CreateFootprint();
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

            // Mouse: when the mouse moves, the cursor jumps to the cell under it.
            Vector2 mouse = playerInput.actions["Point"].ReadValue<Vector2>();
            if (mouse != lastMouseScreen)
            {
                lastMouseScreen = mouse;
                Cell = Model.WorldToCell(mainCamera.ScreenToWorldPoint(mouse));
            }

            // Gamepad stick or d-pad: one cell per press, repeating while held.
            Vector2 move = playerInput.actions["Move"].ReadValue<Vector2>();
            int x = 0;
            int y = 0;
            if (move.x > stickThreshold) x = 1;
            if (move.x < -stickThreshold) x = -1;
            if (move.y > stickThreshold) y = 1;
            if (move.y < -stickThreshold) y = -1;

            Cell += moveRepeat.Tick(new Vector2Int(x, y), Time.unscaledDeltaTime, config.InitialRepeatDelay, config.RepeatRate);
            Cell = new Vector2Int(
                Mathf.Clamp(Cell.x, 0, Model.Columns - 1),
                Mathf.Clamp(Cell.y, 0, Model.Rows - 1));

            // One turn is 90 degrees; +1 is counter-clockwise, so turning right (clockwise) is -1.
            if (playerInput.actions["RotateLeft"].WasPressedThisFrame()) turns += 1;
            if (playerInput.actions["RotateRight"].WasPressedThisFrame()) turns -= 1;

            // Place uses the same button as picking.
            if (playerInput.actions["Pick"].WasPressedThisFrame())
            {
                Place();
            }
        }

        private void Place()
        {
            GridOccupancy occupancy = occupancyBehaviour.Occupancy;

            PlacementResult result = occupancy.TryPlace(footprint, Cell, Rotation, playerIndex, heldItem.Id);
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