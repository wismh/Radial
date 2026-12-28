using Unity.Mathematics;

namespace _Project.Simulation
{
    /// <summary>One piece of matter. Plain data: moved by jobs, drawn with instancing, never a GameObject.</summary>
    public struct Fragment
    {
        public float2 Position;
        public float2 Velocity;

        /// <summary>Place inside the obstacle.</summary>
        public float2 LocalPosition;

        public float2 Size;

        /// <summary>Where it was torn off: the ghost flies from here.</summary>
        public float2 CapturedAt;

        /// <summary>Radians.</summary>
        public float Rotation;
        public float Spin;

        /// <summary>Shrinks from 1 while the hole swallows the fragment.</summary>
        public float Scale;

        /// <summary>Seconds in the current state.</summary>
        public float Age;

        /// <summary>Constant 0..1 that makes neighbours fly a little differently.</summary>
        public float Variation;

        public int Owner;

        /// <summary>Index of an edge mesh, or <see cref="FullCell"/>.</summary>
        public int Mesh;

        public FragmentState State;

        /// <summary>Torn off in this very step.</summary>
        public bool JustCaptured;

        public const int FullCell = -1;

        public readonly bool IsDangerous => State is FragmentState.Attached or FragmentState.Pulled;
    }
}
