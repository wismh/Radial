using System;
using UnityEngine;

namespace _Project.Simulation
{
    /// <summary>Feel of the torn matter. Units and seconds.</summary>
    [Serializable]
    public struct FragmentSettings
    {
        [Tooltip("Acceleration towards the hole at the edge of the field.")]
        public float PullEdge;
        [Tooltip("Acceleration towards the hole near its centre.")]
        public float PullCore;
        [Tooltip("Sideways acceleration: bends the paths into a spiral.")]
        public float Swirl;
        public float Drag;
        public float MaxSpeed;
        [Tooltip("Share of the pull that differs between fragments; without it rows fly in perfect lines.")]
        [Range(0f, 0.5f)] public float PullSpread;
        [Tooltip("Degrees per second.")]
        public float MaxSpin;
        [Tooltip("A swallowed fragment is gone after this time no matter where the hole went.")]
        public float SwallowTime;
        [Range(0f, 1f)] public float WallBounce;

        public static FragmentSettings Default => new()
        {
            PullEdge = 27f,
            PullCore = 90f,
            Swirl = 14f,
            Drag = 1.6f,
            MaxSpeed = 16f,
            PullSpread = 0.12f,
            MaxSpin = 180f,
            SwallowTime = 0.25f,
            WallBounce = 0.25f,
        };
    }
}
