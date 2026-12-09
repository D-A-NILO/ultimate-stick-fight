using UnityEngine;

namespace Wreckyard.Core
{
    [ExecuteAlways]
    [RequireComponent(typeof(Camera))]
    public class GridCameraFit : MonoBehaviour
    {
        [SerializeField] private GridBehaviour grid;
        [SerializeField, Min(0f)] private float margin = 1f;

        private Camera targetCamera;

        private void OnEnable()
        {
            targetCamera = GetComponent<Camera>();
        }

        private void OnValidate()
        {
            if (!GetComponent<Camera>().orthographic)
            {
                Debug.LogWarning($"{nameof(GridCameraFit)} on '{name}' needs an orthographic camera.", this);
            }
        }

        // Runs every frame (and in Edit mode whenever the scene changes), so the camera follows any change to
        // the grid's size or position and to the window's aspect ratio. Fit only writes when a value differs.
        private void LateUpdate()
        {
            Fit();
        }

        public void Fit()
        {
            if (grid == null || grid.Model == null || !targetCamera.orthographic || targetCamera.aspect <= 0f)
            {
                return;
            }

            GridModel model = grid.Model;
            Vector2 gridSize = model.WorldSize;
            Vector3 gridCenter = model.Origin + (Vector3)(gridSize * 0.5f);

            var cameraPosition = new Vector3(gridCenter.x, gridCenter.y, transform.position.z);
            if (transform.position != cameraPosition)
            {
                transform.position = cameraPosition;
            }

            float halfHeight = gridSize.y * 0.5f + margin;
            float halfWidth = gridSize.x * 0.5f + margin;
            float orthographicSize = Mathf.Max(halfHeight, halfWidth / targetCamera.aspect);
            if (!Mathf.Approximately(targetCamera.orthographicSize, orthographicSize))
            {
                targetCamera.orthographicSize = orthographicSize;
            }
        }
    }
}
