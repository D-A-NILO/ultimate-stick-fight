using UnityEngine;
using UnityEngine.InputSystem;
using Wreckyard.Core;

namespace Wreckyard.Gameplay
{
    public class PlayerCursorControls : MonoBehaviour, ICursorControls
    {
        [SerializeField] private CursorSettings config;
        [SerializeField] private float stickThreshold = 0.5f;

        private PlayerInput playerInput;
        private Camera mainCamera;
        private KeyRepeat moveRepeat = new KeyRepeat();
        private Vector2 lastMouseScreen;

        private void Awake()
        {
            playerInput = GetComponent<PlayerInput>();
            mainCamera = Camera.main;
        }

        public CursorCommand GetCommand()
        {
            CursorCommand command = new CursorCommand();

            Vector2 move = playerInput.actions["Move"].ReadValue<Vector2>();

            int x = 0;
            int y = 0;

            if (move.x > stickThreshold) x = 1;
            if (move.x < -stickThreshold) x = -1;
            if (move.y > stickThreshold) y = 1;
            if (move.y < -stickThreshold) y = -1;

            command.MoveStep = moveRepeat.Tick(new Vector2Int(x, y), Time.unscaledDeltaTime, config.InitialRepeatDelay, config.RepeatRate);

            if (playerInput.actions["RotateRight"].WasPressedThisFrame()) command.RotateDirection += 1;
            if (playerInput.actions["RotateLeft"].WasPressedThisFrame()) command.RotateDirection -= 1;

            // Place uses the same button as picking.
            command.PlaceRequested = playerInput.actions["Pick"].WasPressedThisFrame();
     
            Vector2 mouse = playerInput.actions["Point"].ReadValue<Vector2>();
            if (mouse != lastMouseScreen)
            {
                lastMouseScreen = mouse;
                command.HasPointer = true;
                command.PointerWorld = mainCamera.ScreenToWorldPoint(mouse);
            }

            return command;
        }
    }
}