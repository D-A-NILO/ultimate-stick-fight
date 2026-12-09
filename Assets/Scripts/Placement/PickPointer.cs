using UnityEngine;
using UnityEngine.InputSystem;
using Wreckyard.Core;

namespace Wreckyard.Gameplay
{
    public class PickPointer : MonoBehaviour
    {

        [SerializeField] private CursorSettings settings;

        private PlayerInput playerInput;
        private SpriteRenderer pointerSprite;
        private GridBehaviour grid;
        private ItemPile pile;
        private Camera mainCamera;
        private Vector3 pointerPosition;

        private void Awake()
        {
            playerInput = GetComponent<PlayerInput>();
            pointerSprite = GetComponent<SpriteRenderer>();
        }

        private void Start()
        {
            // The player number is known by now, so pick this player's color once.
            Color color = settings.GetPlayerColor(playerInput.playerIndex);
            color.a = 1f;
            pointerSprite.sprite = settings.CellSprite;
            pointerSprite.color = color;
            pointerSprite.sortingOrder = settings.CursorSortingOrder;
        }

        private void OnEnable()
        {
            // A cursor spawned from a prefab cannot hold scene references, so it looks them up.
            grid = FindFirstObjectByType<GridBehaviour>();
            pile = FindFirstObjectByType<ItemPile>();
            mainCamera = Camera.main;

            // Every pointer starts in the middle of the screen.
            GridModel model = grid.Model;
            pointerPosition = model.Origin + new Vector3(model.WorldSize.x / 2f, model.WorldSize.y / 2f, 0f);
            pointerSprite.enabled = true;
        }

        private void OnDisable()
        {
            pointerSprite.enabled = false;
        }

        private void Update()
        {
            GridModel model = grid.Model;

            if (playerInput.currentControlScheme == "KeyboardMouse")
            {
                // Mouse: the pointer sits exactly under the mouse.
                Vector2 screenPoint = playerInput.actions["Point"].ReadValue<Vector2>();
                Vector3 world = mainCamera.ScreenToWorldPoint(screenPoint);
                pointerPosition = new Vector3(world.x, world.y, model.Origin.z);
            }
            else
            {
                // Controller: move freely with the stick or the d-pad.
                Vector2 move = playerInput.actions["Move"].ReadValue<Vector2>();
                pointerPosition += (Vector3)(move * settings.PointerSpeed * model.CellSize * Time.deltaTime);
            }

            // Stay inside the grid area.
            pointerPosition.x = Mathf.Clamp(pointerPosition.x, model.Origin.x, model.Origin.x + model.WorldSize.x);
            pointerPosition.y = Mathf.Clamp(pointerPosition.y, model.Origin.y, model.Origin.y + model.WorldSize.y);

            SpriteSizing.SetWorldSize(transform, settings.CellSprite, pointerPosition, Vector2.one * settings.PointerSize * model.CellSize);

            // "Pick" is A / Cross on a controller and the left mouse button on keyboard and mouse.
            if (playerInput.actions["Pick"].WasPressedThisFrame())
            {
                pile.TryPick(playerInput.playerIndex, pointerPosition);
            }
        }
    }
}