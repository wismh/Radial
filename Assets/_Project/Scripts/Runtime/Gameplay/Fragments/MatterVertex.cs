using System.Runtime.InteropServices;
using Unity.Mathematics;
using UnityEngine;

namespace _Project.Fragments
{
    [StructLayout(LayoutKind.Sequential)]
    public struct MatterVertex
    {
        public float3 Position;
        public float3 Normal;
        public Color32 Color;
    }
}
