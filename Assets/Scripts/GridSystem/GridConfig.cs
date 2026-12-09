using UnityEngine;

namespace Wreckyard.Core
{
    [CreateAssetMenu(menuName = "Wreckyard/Grid Config", fileName = "GridConfig")]
    public class GridConfig : ScriptableObject
    {
        [SerializeField, Min(1)] private int columns = 35;
        [SerializeField, Min(1)] private int rows = 19;

        public int Columns => columns;

        public int Rows => rows;

        private void OnValidate()
        {
#if UNITY_EDITOR
            // In Edit mode, scene scripts only update when the scene changes, and editing an asset doesn't
            // count. Ask for one update so GridBehaviour notices the new size straight away.
            UnityEditor.EditorApplication.QueuePlayerLoopUpdate();
#endif
        }
    }
}
