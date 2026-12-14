using UnityEngine;
using UnityEngine.InputSystem;
using Wreckyard.Core;

namespace Wreckyard.Gameplay
{
   
    public class PickPointer : MonoBehaviour
    {
        [SerializeField] private CursorSettings settings;

        [SerializeField] private SpriteRenderer pointerSprite;

        private PlayerInput playerInput;
        private GridBehaviour grid;
        private ItemPile pile;
        private Camera mainCamera;
        private Vector3 pointerPosition;

        private void Awake()
        {
            playerInput = GetComponent<PlayerInput>();
        }

        private void Start()
        {
            Color color = settings.GetPlayerColor(playerInput.playerIndex);
            color.a = 1f;
            pointerSprite.sprite = settings.CellSprite;
            pointerSprite.color = color;
            pointerSprite.sortingOrder = settings.CursorSortingOrder;
        }

        private void OnEnable()
        {
            grid = FindFirstObjectByType<GridBehaviour>();
            pile = FindFirstObjectByType<ItemPile>();
            mainCamera = Camera.main;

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

            if (playerInput.currentControlScheme == "Keyboard and Mouse")
            {
                Vector2 screenPoint = playerInput.actions["Cursor/Point"].ReadValue<Vector2>();
                Vector3 world = mainCamera.ScreenToWorldPoint(screenPoint);
                pointerPosition = new Vector3(world.x, world.y, model.Origin.z);
            }
            else
            {
                Vector2 move = playerInput.actions["Cursor/Move"].ReadValue<Vector2>();
                pointerPosition += (Vector3)(move * settings.PointerSpeed * Time.deltaTime);
            }

           
            pointerPosition.x = Mathf.Clamp(pointerPosition.x, model.Origin.x, model.Origin.x + model.WorldSize.x);
            pointerPosition.y = Mathf.Clamp(pointerPosition.y, model.Origin.y, model.Origin.y + model.WorldSize.y);

            SpriteSizing.SetWorldSize(pointerSprite.transform, settings.CellSprite, pointerPosition, Vector2.one * settings.PointerSize);

            if (playerInput.actions["Cursor/Pick"].WasPressedThisFrame())
            {
                pile.TryPick(playerInput.playerIndex, pointerPosition);
            }
        }
    }
}