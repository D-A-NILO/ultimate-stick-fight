using System;
using UnityEngine;

namespace Wreckyard.Core
{
    [CreateAssetMenu(menuName = "Wreckyard/Grid Lines Config", fileName = "GridLinesConfig")]
    public class GridLinesConfig : ScriptableObject
    {
        public const float MinThickness = 0f;

        [SerializeField] private Sprite lineSprite;
        [SerializeField] private Color lineColor = new Color(1f, 1f, 1f, 0.15f);
        [SerializeField, Min(MinThickness)] private float lineThickness = 0.03f;
        [SerializeField] private Color borderColor = new Color(1f, 1f, 1f, 0.6f);
        [SerializeField, Min(MinThickness)] private float borderThickness = 0.08f;
        [SerializeField] private int sortingOrder = -10;

        public event Action Changed;

        public Sprite LineSprite => lineSprite;

        public Color LineColor => lineColor;

        public float LineThickness => lineThickness;

        public Color BorderColor => borderColor;

        public float BorderThickness => borderThickness;

        public int SortingOrder => sortingOrder;

        private void OnValidate()
        {
            lineThickness = Mathf.Max(MinThickness, lineThickness);
            borderThickness = Mathf.Max(MinThickness, borderThickness);
            Changed?.Invoke();
        }
    }
}
