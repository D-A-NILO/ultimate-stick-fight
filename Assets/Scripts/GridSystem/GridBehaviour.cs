using System;
using UnityEngine;

namespace Wreckyard.Core
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public class GridBehaviour : MonoBehaviour
    {
        [SerializeField] private GridConfig config;

        private GridConfig subscribedConfig;
        private bool hasResizeOverride;
        private int overrideColumns;
        private int overrideRows;
        private Vector3 lastOrigin;

        public event Action<GridModel> Resized;

        public GridConfig Config => config;

        public GridModel Model { get; private set; }

        public void Resize(int columns, int rows)
        {
            hasResizeOverride = true;
            overrideColumns = Mathf.Max(GridConfig.MinCellCount, columns);
            overrideRows = Mathf.Max(GridConfig.MinCellCount, rows);
            Rebuild();
        }

        public void ClearResizeOverride()
        {
            hasResizeOverride = false;
            Rebuild();
        }

        private void OnEnable()
        {
            SubscribeTo(config);
            Rebuild();
        }

        private void OnDisable()
        {
            SubscribeTo(null);
        }

        private void OnValidate()
        {
            if (!isActiveAndEnabled || config == subscribedConfig)
            {
                return;
            }

            SubscribeTo(config);
            HandleConfigChanged();
        }

        private void Update()
        {
            if (config != null && transform.position != lastOrigin)
            {
                Rebuild();
            }
        }

        private void HandleConfigChanged()
        {
            hasResizeOverride = false;
            Rebuild();
        }

        private void SubscribeTo(GridConfig target)
        {
            if (subscribedConfig is not null)
            {
                subscribedConfig.Changed -= HandleConfigChanged;
            }

            subscribedConfig = target;

            if (subscribedConfig is not null)
            {
                subscribedConfig.Changed += HandleConfigChanged;
            }
        }

        private void Rebuild()
        {
            lastOrigin = transform.position;

            if (config == null)
            {
                Model = null;
                Debug.LogWarning($"{nameof(GridBehaviour)} on '{name}' has no {nameof(GridConfig)} assigned.", this);
                return;
            }

            int columns = hasResizeOverride ? overrideColumns : config.Columns;
            int rows = hasResizeOverride ? overrideRows : config.Rows;
            Model = new GridModel(columns, rows, config.CellSize, lastOrigin);
            Resized?.Invoke(Model);
        }
    }
}
