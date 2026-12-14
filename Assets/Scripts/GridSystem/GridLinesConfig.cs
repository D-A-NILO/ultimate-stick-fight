using UnityEngine;

namespace Wreckyard.Core
{
    [CreateAssetMenu(menuName = "Wreckyard/Grid Lines Config", fileName = "GridLinesConfig")]
    public class GridLinesConfig : ScriptableObject
    {
        [SerializeField] private Sprite lineSprite;
        [SerializeField] private Color lineColor = new Color(1f, 1f, 1f, 0.15f);
        [SerializeField, Min(0f)] private float lineThickness = 0.03f;
        [SerializeField] private Color borderColor = new Color(1f, 1f, 1f, 0.6f);
        [SerializeField, Min(0f)] private float borderThickness = 0.08f;
        [SerializeField] private int sortingOrder = -10;

        public Sprite LineSprite => lineSprite;

        public Color LineColor => lineColor;

        public float LineThickness => lineThickness;

        public Color BorderColor => borderColor;

        public float BorderThickness => borderThickness;

        public int SortingOrder => sortingOrder;
    }
}
