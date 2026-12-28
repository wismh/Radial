using System;
using UnityEngine;

namespace _Project.Simulation
{
    /// <summary>Sizes of the hole in world units and how it follows the finger.</summary>
    [Serializable]
    public struct HoleSettings
    {
        [Tooltip("Fragments whose centre is inside this circle are torn off.")]
        public float FieldRadius;
        [Tooltip("Visible disc with its rim. Fragments that cross it are swallowed for good.")]
        public float DiscRadius;
        [Tooltip("Solid body against dark walls: the spiral without the rim, so the hole does not catch on corners.")]
        public float BodyRadius;
        [Tooltip("Seconds of exponential smoothing behind the finger.")]
        public float FollowTime;
        [Tooltip("How far the finger may run ahead of a hole that is stuck behind a wall.")]
        public float Leash;

        public static HoleSettings Default => new()
        {
            FieldRadius = 4f,
            DiscRadius = 1.2f,
            BodyRadius = 1f,
            FollowTime = 0.04f,
            Leash = 2.5f,
        };
    }
}
