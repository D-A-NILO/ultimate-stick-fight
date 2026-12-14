using UnityEngine;
using Wreckyard.Core;

namespace Wreckyard.Gameplay
{
    // Shows a see-through copy of the held item at the cursor. Green = fits, red = blocked.
    [RequireComponent(typeof(BuildCursor))]
    public class GhostPreview : MonoBehaviour
    {
        private BuildCursor cursor;
        private GameObject ghost;
        private SpriteRenderer[] ghostSprites;

        private void Awake()
        {
            cursor = GetComponent<BuildCursor>();
        }

        private void OnDisable()
        {
            RemoveGhost();
        }

        private void LateUpdate()
        {
            if (!cursor.isActiveAndEnabled || !cursor.IsReady)
            {
                RemoveGhost();
                return;
            }

            if (ghost == null)
            {
                CreateGhost();
            }

            GridModel model = cursor.Model;
            ghost.transform.SetPositionAndRotation(model.CellToWorldCenter(cursor.Cell), Quaternion.Euler(0f, 0f, 90f * cursor.Rotation));

            Color tint = cursor.CanPlace ? cursor.Config.GhostValidColor : cursor.Config.GhostInvalidColor;
            foreach (SpriteRenderer sprite in ghostSprites)
            {
                sprite.color = tint;
            }
        }

        private void CreateGhost()
        {
            ghost = Instantiate(cursor.HeldItem.Prefab);

            // The ghost must not block anything or be picked up.
            foreach (Collider2D collider in ghost.GetComponentsInChildren<Collider2D>())
            {
                collider.enabled = false;
            }

            ghostSprites = ghost.GetComponentsInChildren<SpriteRenderer>();
            foreach (SpriteRenderer sprite in ghostSprites)
            {
                sprite.sortingOrder = cursor.Config.GhostSortingOrder;
            }
        }

        private void RemoveGhost()
        {
            if (ghost != null)
            {
                Destroy(ghost);
            }

            // Destroy only happens at the end of the frame, so forget the old ghost now.
            ghost = null;
            ghostSprites = null;
        }
    }
}