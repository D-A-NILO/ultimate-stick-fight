using UnityEngine;
using UnityEngine.InputSystem;
using Wreckyard.Core;

namespace Wreckyard.Gameplay
{
    [RequireComponent(typeof(PlayerInput))]
    public class PlayerCursorControls : MonoBehaviour, ICursorControls
    {
        [SerializeField] private CursorSettings config;
        [SerializeField] private float stickThreshold = 0.5f;

        private PlayerInput playerInput;
        private KeyRepeat moveRepeat = new KeyRepeat();

        private void Awake()
        {
            playerInput = GetComponent<PlayerInput>();
        }

        public CursorCommand GetCommand()
        {
            Vector2 move = playerInput.actions["Move"].ReadValue<Vector2>();

            int x = 0;
            int y = 0;

            if (move.x > stickThreshold) x = 1;
            if (move.x < -stickThreshold) x = -1;
            if (move.y > stickThreshold) y = 1;
            if (move.y < -stickThreshold) y = -1;

            Vector2Int step = moveRepeat.Tick(new Vector2Int(x, y), Time.unscaledDeltaTime, config.InitialRepeatDelay, config.RepeatRate);

            return new CursorCommand(step, 0, CursorCommand.NoSlot, false, false);
        }
    }
}