using Unity.Mathematics;

namespace _Project.Simulation
{
    /// <summary>
    /// What a torn fragment does in the third dimension. Only the eye needs it: it is kept apart from
    /// <see cref="Fragment"/>, so the rules cannot start to depend on it.
    /// </summary>
    public struct FragmentTumble
    {
        /// <summary>Added to the place in the obstacle. Negative is closer to the player.</summary>
        public float Depth;
        public float DepthVelocity;
        public quaternion Rotation;

        /// <summary>Radians per second around each axis.</summary>
        public float3 Spin;

        /// <summary>0 is a part of the obstacle, grows to 1 after it was torn off.</summary>
        public float Looseness;

        public static FragmentTumble Still => new() { Rotation = quaternion.identity };
    }
}
