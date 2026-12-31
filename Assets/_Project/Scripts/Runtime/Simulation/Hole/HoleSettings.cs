using System;
using UnityEngine;

namespace _Project.Simulation
{
    /// <summary>Sizes of the hole in world units and how it follows the finger.</summary>
    [Serializable]
    public struct HoleSettings
    {
        [Tooltip("Fragments whose centre is inside this circle are torn off and pulled.")]
        public float FieldRadius;
        [Tooltip("Visible disc with its rim. Fragments that cross it are swallowed for good.")]
        public float DiscRadius;
        [Tooltip("Seconds of exponential smoothing behind the finger.")]
        public float FollowTime;

        public static HoleSettings Default => new()
        {
            FieldRadius = 3.6f,
            DiscRadius = 1.2f,
            FollowTime = 0.04f,
        };
    }
}
