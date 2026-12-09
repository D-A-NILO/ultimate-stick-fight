using UnityEngine;

namespace Wreckyard.Core
{
    // Owns the scene's GridOccupancy. It is created on the first frame the grid has a model, and the same
    // instance is then kept for this component's lifetime, so other systems can hold on to it.
    // Runs right after GridBehaviour (-100) and before gameplay scripts such as BuildCursor (0), so a placement
    // is never checked against last frame's grid size.
    [DefaultExecutionOrder(-90)]
    [DisallowMultipleComponent]
    public class GridOccupancyBehaviour : MonoBehaviour
    {
        [SerializeField] private GridBehaviour grid;
        [SerializeField] private PlacementConfig config;

        public GridOccupancy Occupancy { get; private set; }

        public PlacementConfig Config => config;

        // Checked every frame, so a grid resize or a config edit in the Inspector is applied in the same frame.
        private void Update()
        {
            GridModel model = grid.Model;
            if (model == null)
            {
                return;
            }

            if (Occupancy == null)
            {
                Occupancy = new GridOccupancy(model, config.SpawnZoneRadius);
                return;
            }

            Occupancy.SpawnZoneRadius = config.SpawnZoneRadius;
            if (Occupancy.Model != model)
            {
                Occupancy.ApplyModel(model);
            }
        }
    }
}
