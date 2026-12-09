using UnityEngine;
using UnityEngine.InputSystem;
using Wreckyard.Core;

namespace Wreckyard.Gameplay
{
    // Draws the square under a player's build cursor in their colour, and flashes it red when a placement fails.
    [RequireComponent(typeof(BuildCursor))]
    public class CursorHighlight : MonoBehaviour
    {
        private BuildCursor cursor;
        private PlayerInput playerInput;
        private SpriteRenderer highlight;
        private float flashRemaining;

        private void Awake()
        {
            cursor = GetComponent<BuildCursor>();
            playerInput = GetComponent<PlayerInput>();
        }

        private void OnEnable()
        {
            cursor.PlacementFailed += HandlePlacementFailed;
        }

        private void OnDisable()
        {
            cursor.PlacementFailed -= HandlePlacementFailed;
            flashRemaining = 0f;

            if (highlight != null)
            {
                Destroy(highlight.gameObject);
            }

            highlight = null;
        }

        private void LateUpdate()
        {
            flashRemaining = Mathf.Max(0f, flashRemaining - Time.unscaledDeltaTime);

            CursorSettings config = cursor.Config;
            if (!cursor.isActiveAndEnabled || !cursor.IsReady || config.CellSprite == null)
            {
                if (highlight != null)
                {
                    highlight.enabled = false;
                }

                return;
            }

            if (highlight == null)
            {
                highlight = new GameObject("Cursor Highlight").AddComponent<SpriteRenderer>();
            }

            highlight.enabled = true;
            highlight.sprite = config.CellSprite;
            highlight.sortingOrder = config.CursorSortingOrder;

            Color baseColor = config.GetPlayerColor(playerInput.playerIndex);
            float duration = config.FailFlashDuration;
            if (flashRemaining > 0f && duration > 0f)
            {
                highlight.color = Color.Lerp(baseColor, config.FailFlashColor, flashRemaining / duration);
            }
            else
            {
                highlight.color = baseColor;
            }

            GridModel model = cursor.Model;
            SpriteSizing.SetWorldSize(highlight.transform, config.CellSprite, model.CellToWorldCenter(cursor.Cell), Vector2.one);
        }

        private void HandlePlacementFailed()
        {
            flashRemaining = cursor.Config.FailFlashDuration;
        }
    }
}
