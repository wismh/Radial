using System;
using UnityEngine;

namespace _Project.Fragments
{
    [Serializable]
    public sealed class FragmentMaterials
    {
        [SerializeField] private Material matter;
        [SerializeField] private Material edges;

        /// <summary>Full cells, instanced.</summary>
        public Material Matter => matter;

        /// <summary>Vertex-coloured dynamic mesh.</summary>
        public Material Edges => edges;
    }
}
