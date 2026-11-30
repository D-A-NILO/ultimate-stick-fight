using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using Wreckyard.Core;

namespace Wreckyard.Gameplay
{
    [DisallowMultipleComponent]
    public class KeyboardPlacementInput : MonoBehaviour, IPlacementIntentSource
    {
        [SerializeField] private PlacementCursorConfig config;

        [Header("Move")]
        [SerializeField] private Key moveUp = Key.W;
        [SerializeField] private Key moveDown = Key.S;
        [SerializeField] private Key moveLeft = Key.A;
        [SerializeField] private Key moveRight = Key.D;

        [Header("Rotate")]
        [SerializeField] private Key rotateCounterClockwise = Key.Q;
        [SerializeField] private Key rotateClockwise = Key.E;

        [Header("Place")]
        [SerializeField] private Key[] placeSlotKeys = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5 };

        [Header("Extras")]
        [SerializeField] private Key bomb = Key.B;
        [SerializeField] private Key clear = Key.Backspace;

        private readonly HoldRepeat moveRepeat = new HoldRepeat();

        public PlacementIntent ReadIntent()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                moveRepeat.Reset();
                return PlacementIntent.None;
            }

            var heldDirection = new Vector2Int(
                Axis(keyboard, moveLeft, moveRight),
                Axis(keyboard, moveDown, moveUp));

            float delay = config != null ? config.InitialRepeatDelay : 0f;
            float rate = config != null ? config.RepeatRate : 0f;
            Vector2Int step = moveRepeat.Tick(heldDirection, Time.unscaledDeltaTime, delay, rate);

            int rotate = (WasPressed(keyboard, rotateCounterClockwise) ? 1 : 0) - (WasPressed(keyboard, rotateClockwise) ? 1 : 0);

            return new PlacementIntent(step, rotate, PressedSlot(keyboard), WasPressed(keyboard, bomb), WasPressed(keyboard, clear));
        }

        public string DescribeBindings()
        {
            Keyboard keyboard = Keyboard.current;
            int slotCount = placeSlotKeys != null ? placeSlotKeys.Length : 0;
            var slotLabels = new string[slotCount];
            for (int i = 0; i < slotCount; i++)
            {
                slotLabels[i] = Label(keyboard, placeSlotKeys[i]);
            }

            return $"{Label(keyboard, moveUp)} {Label(keyboard, moveLeft)} {Label(keyboard, moveDown)} {Label(keyboard, moveRight)}   Move (hold to repeat)\n"
                + $"{Label(keyboard, rotateCounterClockwise)} / {Label(keyboard, rotateClockwise)}   Rotate counter-clockwise / clockwise\n"
                + $"{string.Join(" ", slotLabels)}   Place slot 1 to {slotCount}\n"
                + $"{Label(keyboard, bomb)}   Bomb around the cursor\n"
                + $"{Label(keyboard, clear)}   Clear all placed items";
        }

        private void OnEnable()
        {
            if (config == null)
            {
                Debug.LogWarning($"{nameof(KeyboardPlacementInput)} on '{name}' has no {nameof(PlacementCursorConfig)}; held keys will not repeat.", this);
            }
        }

        private void OnDisable()
        {
            moveRepeat.Reset();
        }

        private int PressedSlot(Keyboard keyboard)
        {
            if (placeSlotKeys == null)
            {
                return PlacementIntent.NoSlot;
            }

            for (int slot = 0; slot < placeSlotKeys.Length; slot++)
            {
                if (WasPressed(keyboard, placeSlotKeys[slot]))
                {
                    return slot;
                }
            }

            return PlacementIntent.NoSlot;
        }

        private static int Axis(Keyboard keyboard, Key negative, Key positive)
        {
            return (IsPressed(keyboard, positive) ? 1 : 0) - (IsPressed(keyboard, negative) ? 1 : 0);
        }

        private static bool IsPressed(Keyboard keyboard, Key key)
        {
            KeyControl control = GetControl(keyboard, key);
            return control != null && control.isPressed;
        }

        private static bool WasPressed(Keyboard keyboard, Key key)
        {
            KeyControl control = GetControl(keyboard, key);
            return control != null && control.wasPressedThisFrame;
        }

        private static string Label(Keyboard keyboard, Key key)
        {
            if (key == Key.None)
            {
                return "-";
            }

            KeyControl control = GetControl(keyboard, key);
            return control != null && !string.IsNullOrEmpty(control.displayName) ? control.displayName : key.ToString();
        }

        private static KeyControl GetControl(Keyboard keyboard, Key key)
        {
            if (keyboard == null || key == Key.None)
            {
                return null;
            }

            int index = (int)key - 1;
            return index >= 0 && index < keyboard.allKeys.Count ? keyboard[key] : null;
        }
    }
}
