using System;
using UnityEngine;

namespace _Project.Simulation
{
    /// <summary>A cell of a sliced shape.</summary>
    [Serializable]
    public struct FragmentSeed
    {
        public Vector2 LocalPosition;
        public Vector2 Size;

        [Tooltip("Index of the edge mesh of the shape, -1 for a full cell: all full cells share one quad.")]
        public int Mesh;

        [Tooltip("Column and row in the grid of the shape.")]
        public Vector2Int Cell;
    }
}
