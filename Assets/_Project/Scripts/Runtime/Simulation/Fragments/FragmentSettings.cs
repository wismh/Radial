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
        [Tooltip("Drag inside the field. Together with the pull it sets the pace at which matter keeps up with the hole.")]
        public float FieldDrag;
        [Tooltip("Drag outside the field. Strong: a fragment the hole ran away from stops where it was left.")]
        public float FreeDrag;
        [Tooltip("A step at this speed must stay shorter than half of the thinnest wall plus a fragment.")]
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
            PullEdge = 70f,
            PullCore = 240f,
            Swirl = 10f,
            FieldDrag = 6f,
            FreeDrag = 14f,
            MaxSpeed = 16f,
            PullSpread = 0.12f,
            MaxSpin = 180f,
            SwallowTime = 0.25f,
            WallBounce = 0.25f,
        };
    }
}
