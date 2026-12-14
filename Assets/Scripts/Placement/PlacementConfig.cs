using UnityEngine;

namespace Wreckyard.Core
{
    [CreateAssetMenu(menuName = "Wreckyard/Placement Config", fileName = "PlacementConfig")]
    public class PlacementConfig : ScriptableObject
    {
        [SerializeField, Min(0)] private int spawnZoneRadius = 3;
        [SerializeField] private Vector2Int bombSize = new Vector2Int(3, 3);

        // Cells protected around each spawn point in every direction (a square).
        public int SpawnZoneRadius => spawnZoneRadius;

        // Width and height of the bomb's blast area in cells.
        public Vector2Int BombSize => bombSize;
    }
}
