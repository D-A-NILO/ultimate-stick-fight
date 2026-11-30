using UnityEngine;
using Wreckyard.Core;

namespace Wreckyard.Gameplay
{
    [DisallowMultipleComponent]
    public class PlacementCursorHighlight : MonoBehaviour
    {
        private const string ObjectName = "Placement Cursor Highlight";

        [SerializeField] private PlacementCursor cursor;

        private PlacementCursor subscribedCursor;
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

            PlacementCursorConfig config = cursor != null ? cursor.Config : null;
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

            float duration = config.FailFlashDuration;
            target.color = flashRemaining > 0f && duration > 0f
                ? Color.Lerp(config.CursorColor, config.FailFlashColor, flashRemaining / duration)
                : config.CursorColor;

            SpriteSizing.SetWorldSize(target.transform, config.CellSprite, model.CellToWorldCenter(cursor.Cell), Vector2.one * model.CellSize);
        }

        private bool HasSprite(PlacementCursorConfig config)
        {
            if (config.CellSprite != null)
            {
                warnedMissingSprite = false;
                return true;
            }

            if (!warnedMissingSprite)
            {
                warnedMissingSprite = true;
                Debug.LogWarning($"{nameof(PlacementCursorHighlight)} on '{name}': the {nameof(PlacementCursorConfig)} has no cell sprite.", this);
            }

            return false;
        }

        private void HandlePlacementFailed()
        {
            PlacementCursorConfig config = cursor != null ? cursor.Config : null;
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
                highlight = new GameObject(ObjectName).AddComponent<SpriteRenderer>();
            }

            return highlight;
        }

        private void SubscribeTo(PlacementCursor target)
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
