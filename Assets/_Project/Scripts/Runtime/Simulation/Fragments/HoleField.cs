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
    }
}
