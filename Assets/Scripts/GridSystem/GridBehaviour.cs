using System;
using UnityEngine;

namespace Wreckyard.Core
{
    // Runs before other scripts each frame, so everything reading the grid this frame sees the same model.
    [DefaultExecutionOrder(-100)]
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public class GridBehaviour : MonoBehaviour
    {
        [SerializeField] private GridConfig config;

        public event Action<GridModel> Resized;

        public GridConfig Config => config;

        public GridModel Model { get; private set; }

        private void OnEnable()
        {
            Rebuild();
        }

        // Checked every frame (and in Edit mode whenever the scene or the config changes), so moving the grid
        // or editing its config in the Inspector rebuilds it.
        private void Update()
        {
            if (HasChanged())
            {
                Rebuild();
            }
        }

        private bool HasChanged()
        {
            if (config == null)
            {
                return Model != null;
            }

            return Model == null
                || Model.Columns != config.Columns
                || Model.Rows != config.Rows
                || Model.Origin != transform.position;
        }

        private void Rebuild()
        {
            if (config == null)
            {
                Model = null;
                Debug.LogWarning($"{nameof(GridBehaviour)} on '{name}' has no {nameof(GridConfig)} assigned.", this);
                return;
            }

            Model = new GridModel(config.Columns, config.Rows, transform.position);
            Resized?.Invoke(Model);
        }
    }
}
