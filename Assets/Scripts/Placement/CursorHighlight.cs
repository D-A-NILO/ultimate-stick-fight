using UnityEngine;
using UnityEngine.InputSystem;
using Wreckyard.Core;

namespace Wreckyard.Gameplay
{
    public class CursorHighlight : MonoBehaviour
    {


        [SerializeField] private BuildCursor cursor;
        [SerializeField] private PlayerInput playerInput;

        private BuildCursor subscribedCursor;
        private SpriteRenderer highlight;
        private float flashRemaining;
        private bool warnedMissingSprite;

        private void OnEnable()
        {
            SubscribeTo(cursor);
        }

        private void OnDisable()
        {
            SubscribeTo(null);
            flashRemaining = 0f;

            if (highlight != null)
            {
                Destroy(highlight.gameObject);
            }

            highlight = null;
        }

        private void OnValidate()
        {
            if (Application.isPlaying && isActiveAndEnabled && cursor != subscribedCursor)
            {
                SubscribeTo(cursor);
            }
        }

        private void LateUpdate()
        {
            flashRemaining = Mathf.Max(0f, flashRemaining - Time.unscaledDeltaTime);

            CursorSettings config = cursor != null ? cursor.Config : null;
            if (config == null || !cursor.isActiveAndEnabled || !cursor.IsReady || !HasSprite(config))
            {
                SetVisible(false);
                return;
            }

            GridModel model = cursor.Model;
            SpriteRenderer target = GetOrCreateRenderer();
            target.enabled = true;
            target.sprite = config.CellSprite;
            target.sortingOrder = config.CursorSortingOrder;

            Color baseColor = config.CursorColor;
            if (playerInput != null)
            {
                baseColor = config.GetPlayerColor(playerInput.playerIndex);
            }

            float duration = config.FailFlashDuration;
            if (flashRemaining > 0f && duration > 0f)
            {
                target.color = Color.Lerp(baseColor, config.FailFlashColor, flashRemaining / duration);
            }
            else
            {
                target.color = baseColor;
            }

            SpriteSizing.SetWorldSize(target.transform, config.CellSprite, model.CellToWorldCenter(cursor.Cell), Vector2.one * model.CellSize);
        }

        private bool HasSprite(CursorSettings config)
        {
            if (config.CellSprite != null)
            {
                warnedMissingSprite = false;
                return true;
            }

            if (!warnedMissingSprite)
            {
                warnedMissingSprite = true;
                Debug.LogWarning($"{nameof(CursorHighlight)} on '{name}': the {nameof(CursorSettings)} has no cell sprite.", this);
            }

            return false;
        }

        private void HandlePlacementFailed()
        {
            CursorSettings config = cursor != null ? cursor.Config : null;
            flashRemaining = config != null ? config.FailFlashDuration : 0f;
        }

        private void SetVisible(bool visible)
        {
            if (highlight != null)
            {
                highlight.enabled = visible;
            }
        }

        private SpriteRenderer GetOrCreateRenderer()
        {
            if (highlight == null)
            {
                highlight = new GameObject("Cursor Highlight").AddComponent<SpriteRenderer>();
            }

            return highlight;
        }

        private void SubscribeTo(BuildCursor target)
        {
            if (subscribedCursor is not null)
            {
                subscribedCursor.PlacementFailed -= HandlePlacementFailed;
            }

            subscribedCursor = target;

            if (subscribedCursor is not null)
            {
                subscribedCursor.PlacementFailed += HandlePlacementFailed;
            }
        }
    }
}