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
        private GridBehaviour subscribedGrid;
        private float lastAspect;

        private Camera TargetCamera
        {
            get
            {
                if (targetCamera == null)
                {
                    targetCamera = GetComponent<Camera>();
                }

                return targetCamera;
            }
        }

        public void Fit()
        {
            if (grid == null || grid.Model == null)
            {
                return;
            }

            Camera cam = TargetCamera;
            float aspect = cam.aspect;
            if (aspect <= 0f)
            {
                return;
            }

            lastAspect = aspect;

            if (!cam.orthographic)
            {
                Debug.LogWarning($"{nameof(GridCameraFit)} on '{name}' needs an orthographic camera.", this);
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
            float orthographicSize = Mathf.Max(halfHeight, halfWidth / aspect);
            if (!Mathf.Approximately(cam.orthographicSize, orthographicSize))
            {
                cam.orthographicSize = orthographicSize;
            }
        }

        private void OnEnable()
        {
            SubscribeTo(grid);
            Fit();
        }

        private void OnDisable()
        {
            SubscribeTo(null);
        }

        private void OnValidate()
        {
            if (!isActiveAndEnabled)
            {
                return;
            }

            if (grid != subscribedGrid)
            {
                SubscribeTo(grid);
            }

            Fit();
        }

        private void LateUpdate()
        {
            if (!Mathf.Approximately(TargetCamera.aspect, lastAspect))
            {
                Fit();
            }
        }

        private void HandleGridResized(GridModel model)
        {
            Fit();
        }

        private void SubscribeTo(GridBehaviour target)
        {
            if (subscribedGrid is not null)
            {
                subscribedGrid.Resized -= HandleGridResized;
            }

            subscribedGrid = target;

            if (subscribedGrid is not null)
            {
                subscribedGrid.Resized += HandleGridResized;
            }
        }
    }
}
