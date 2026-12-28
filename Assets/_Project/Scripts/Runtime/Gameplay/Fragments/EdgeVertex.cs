using System.Runtime.InteropServices;
using Unity.Mathematics;
using UnityEngine;

namespace _Project.Fragments
{
    [StructLayout(LayoutKind.Sequential)]
    public struct EdgeVertex
    {
        public float3 Position;
        public Color32 Color;
    }
}
