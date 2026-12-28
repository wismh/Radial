using Unity.Mathematics;

namespace _Project.Simulation
{
    /// <summary>The hole as fragments see it in one step.</summary>
    public struct HoleField
    {
        public float2 Center;
        public float FieldRadius;
        public float DiscRadius;

        /// <summary>1 normally, 0 for a hole that no longer pulls.</summary>
        public float Strength;
    }
}
