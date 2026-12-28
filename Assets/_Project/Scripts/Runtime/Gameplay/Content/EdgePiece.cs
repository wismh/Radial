using System;
using UnityEngine;

namespace _Project.Content
{
    /// <summary>Mesh of a cell cut by the outline of a shape. Relative to the centre of the fragment.</summary>
    [Serializable]
    public struct EdgePiece
    {
        public Vector2[] Vertices;
        public int[] Triangles;
    }
}
