using Unity.Mathematics;

namespace _Project.Simulation
{
    /// <summary>Solid rotated rectangle.</summary>
    public readonly struct WallSegment
    {
        public readonly float2 Center;
        public readonly float2 HalfSize;

        /// <summary>Direction of the local X axis: (cos, sin).</summary>
        public readonly float2 Axis;

        public WallSegment(float2 center, float2 size, float radians)
        {
            Center = center;
            HalfSize = size * 0.5f;
            math.sincos(radians, out float sin, out float cos);
            Axis = new float2(cos, sin);
        }
    }
}
