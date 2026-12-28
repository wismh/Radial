using Unity.Mathematics;

namespace _Project.Simulation
{
    /// <summary>Part of the world the camera shows.</summary>
    public readonly struct ViewBounds
    {
        public readonly float2 Center;
        public readonly float2 HalfSize;

        public ViewBounds(float2 center, float2 halfSize)
        {
            Center = center;
            HalfSize = halfSize;
        }

        public float Bottom => Center.y - HalfSize.y;

        public float Top => Center.y + HalfSize.y;
    }
}
