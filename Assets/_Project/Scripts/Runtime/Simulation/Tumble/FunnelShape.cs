using Unity.Mathematics;

namespace _Project.Simulation
{
    /// <summary>Profile of the hole. The model of the hole and the fall of the fragments share it.</summary>
    public static class FunnelShape
    {
        public const float Depth = 1.5f;

        /// <summary>
        /// The player looks from above, so a straight funnel would throw its core far aside. It leans along the look:
        /// 0 is a straight funnel, 1 hides the depth completely.
        /// </summary>
        public const float Lean = 0.65f;

        private const float Steepness = 1.7f;

        /// <param name="share">Distance from the axis: 0 is the core, 1 is the edge.</param>
        public static float DepthAt(float share) => Depth * math.pow(1f - math.saturate(share), Steepness);
    }
}
