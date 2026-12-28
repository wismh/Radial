using System;
using MyToolkit.Audio;
using UnityEngine;

namespace _Project.Feel
{
    /// <summary>One row of the feel table: everything that happens on an event.</summary>
    [Serializable]
    public struct FeelReaction
    {
        public FeelEvent Event;
        [Range(0f, 1f)] public float Trauma;
        [Tooltip("Camera punch: 0.02 is 2 % closer, negative is further.")]
        public float Zoom;
        public HapticKind Haptic;
        public SoundData Sound;
        [Tooltip("Repeated events climb a scale.")]
        public bool IsMelodic;
        public float HitStopSeconds;
        public FxId Fx;
    }
}
