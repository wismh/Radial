using System;
using UnityEngine;

namespace _Project.Content
{
    /// <summary>
    /// Closed mesh of a cell cut by the outline of a shape. Relative to the centre of the fragment; z goes from -0.5
    /// to 0.5 and is stretched to the thickness of the drawn layer.
    /// </summary>
    [Serializable]
    public struct EdgePiece
    {
        public Vector3[] Vertices;
        public Vector3[] Normals;

        [Tooltip("How much the front of a dome stands out here. Not stretched with the thickness.")]
        public float[] Bulges;
        public int[] Triangles;
    }
}
