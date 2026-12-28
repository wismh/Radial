using _Project.Content;
using _Project.Simulation;
using UnityEngine;

namespace _Project.Editor.Slicing
{
    public sealed class SliceResult
    {
        public Vector2Int Grid;
        public Vector2 CellSize;
        public Vector2 Origin;
        public float Area;

        /// <summary>The untouched model.</summary>
        public VolumeBuilder Whole;
        public FragmentSeed[] Fragments;
        public EdgePiece[] Edges;
    }
}
