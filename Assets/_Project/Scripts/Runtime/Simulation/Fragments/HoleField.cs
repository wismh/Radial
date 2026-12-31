using Unity.Mathematics;

namespace _Project.Simulation
{
    /// <summary>The hole as fragments see it in one step.</summary>
    public struct HoleField
    {
        public float2 Center;
        public float FieldRadius;
        public float DiscRadius;

        /// <summary>
        /// The hole tears nothing above this height: it must not eat a block the player has not seen yet.
        /// </summary>
        public float Ceiling;

        /// <summary>Inside the ring: the hole tears off and pulls.</summary>
        public readonly bool Pulls(float2 point) => math.distancesq(point, Center) < FieldRadius * FieldRadius;

        /// <summary>Over the rim: there is no way back.</summary>
        public readonly bool Swallows(float2 point) => math.distancesq(point, Center) < DiscRadius * DiscRadius;
    }
}
