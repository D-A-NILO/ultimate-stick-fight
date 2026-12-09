using UnityEngine;

namespace Wreckyard.Core
{
    [CreateAssetMenu(menuName = "Wreckyard/Cursor Settings", fileName = "CursorSettings")]
    public class CursorSettings : ScriptableObject
    {
        [Header("Input repeat")]
        [SerializeField, Min(0f)] private float initialRepeatDelay = 0.35f;
        [SerializeField, Min(0f)] private float repeatRate = 12f;

        [Header("Pick pointer")]
        [SerializeField, Min(0f)] private float pointerSpeed = 15f;
        [SerializeField, Min(0.1f)] private float pointerSize = 0.6f;

        [Header("Placement")]
        [SerializeField, Min(0)] private int ownerIndex;
        [SerializeField, Min(0)] private int startingSlot;

        [Header("Visuals")]
        [SerializeField] private Sprite cellSprite;
        [SerializeField] private Color cursorColor = new Color(1f, 0.9f, 0.2f, 0.55f);
        [SerializeField]
        private Color[] playerColors =
        {
            new Color(0.95f, 0.25f, 0.25f, 0.6f),
            new Color(0.25f, 0.5f, 0.95f, 0.6f),
            new Color(0.3f, 0.85f, 0.35f, 0.6f),
            new Color(0.95f, 0.85f, 0.2f, 0.6f)
        };
        [SerializeField] private Color failFlashColor = new Color(1f, 0.15f, 0.15f, 0.95f);
        [SerializeField, Min(0f)] private float failFlashDuration = 0.25f;
        [SerializeField] private Color ghostValidColor = new Color(0.2f, 0.9f, 0.3f, 0.5f);
        [SerializeField] private Color ghostInvalidColor = new Color(0.95f, 0.2f, 0.2f, 0.5f);
        [SerializeField] private int ghostSortingOrder = 10;
        [SerializeField] private int cursorSortingOrder = 20;

        public float InitialRepeatDelay => initialRepeatDelay;

        public float RepeatRate => repeatRate;

        // How fast the pick pointer moves, in cells per second.
        public float PointerSpeed => pointerSpeed;

        // Width of the pick pointer, in cells.
        public float PointerSize => pointerSize;

        public int OwnerIndex => Mathf.Max(0, ownerIndex);

        public int StartingSlot => Mathf.Max(0, startingSlot);

        public Sprite CellSprite => cellSprite;

        public Color CursorColor => cursorColor;

        public Color FailFlashColor => failFlashColor;

        public float FailFlashDuration => failFlashDuration;

        public Color GhostValidColor => ghostValidColor;

        public Color GhostInvalidColor => ghostInvalidColor;

        public int GhostSortingOrder => ghostSortingOrder;

        public int CursorSortingOrder => cursorSortingOrder;

        public Color GetPlayerColor(int playerIndex)
        {
            if (playerColors == null || playerColors.Length == 0)
            {
                return cursorColor;
            }

            return playerColors[playerIndex % playerColors.Length];
        }
    }
}