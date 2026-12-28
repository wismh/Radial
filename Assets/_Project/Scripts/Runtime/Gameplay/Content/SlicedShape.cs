using System.Collections.Generic;
using System.Linq;
using _Project.Levels;
using _Project.Simulation;
using UnityEngine;

namespace _Project.Content
{
    /// <summary>
    /// A shape cut into fragments in the editor: the whole mesh for the untouched obstacle and the cells it falls
    /// into. Nothing is sliced while the game runs. Made by Tools/Radial/Rebuild Shapes, not by hand.
    /// </summary>
    public sealed class SlicedShape : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private Mesh whole;
        [SerializeField] private Vector2Int grid;
        [SerializeField] private Vector2 cellSize;
        [Tooltip("Bottom left corner of the grid.")]
        [SerializeField] private Vector2 origin;
        [SerializeField] private float area;
        [Tooltip("Above zero: the untouched body is a circle and can roll.")]
        [SerializeField] private float circleRadius;
        [SerializeField] private ColliderPart[] colliderParts;
        [SerializeField] private FragmentSeed[] fragments;
        [SerializeField] private EdgePiece[] edges;

        public string Id => id;

        public Mesh Whole => whole;

        public Vector2Int Grid => grid;

        public Vector2 CellSize => cellSize;

        public Vector2 Origin => origin;

        public float Area => area;

        public float CircleRadius => circleRadius;

        public IReadOnlyList<ColliderPart> ColliderParts => colliderParts;

        public IReadOnlyList<FragmentSeed> Fragments => fragments;

        public IReadOnlyList<EdgePiece> Edges => edges;

        public ShapeFootprint Footprint => new(
            colliderParts.Select(part => part.Points.Select(p => new Point2(p.x, p.y)).ToArray()).ToArray(),
            fragments.Length);

#if UNITY_EDITOR
        /// <summary>Editor only: written by the slicer.</summary>
        public void Fill(
            string shapeId,
            Mesh wholeMesh,
            Vector2Int gridSize,
            Vector2 cell,
            Vector2 gridOrigin,
            float totalArea,
            float radius,
            ColliderPart[] parts,
            FragmentSeed[] seeds,
            EdgePiece[] edgePieces)
        {
            id = shapeId;
            whole = wholeMesh;
            grid = gridSize;
            cellSize = cell;
            origin = gridOrigin;
            area = totalArea;
            circleRadius = radius;
            colliderParts = parts;
            fragments = seeds;
            edges = edgePieces;
        }
#endif
    }
}
