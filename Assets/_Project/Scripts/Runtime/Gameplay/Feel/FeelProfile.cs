using System.Collections.Generic;
using MyToolkit.Audio;
using UnityEngine;

namespace _Project.Feel
{
    /// <summary>Feel of the game as data: a new reaction is a new row here, not new code.</summary>
    [CreateAssetMenu(menuName = "Configurations/Feel/" + nameof(FeelProfile), fileName = nameof(FeelProfile))]
    public sealed class FeelProfile : ScriptableObject
    {
        [SerializeField] private FeelReaction[] reactions;
        [Header("Camera")]
        [SerializeField] private float maxShakeOffset = 0.18f;
        [SerializeField] private float maxShakeDegrees = 1.2f;
        [Tooltip("Constant tremble at full intake. The player aims with the hole, keep it tiny.")]
        [SerializeField] private float intakeShake = 0.02f;
        [Header("Stream of matter")]
        [SerializeField] private AudioClip[] crunches;
        [SerializeField] private float crunchVolume = 0.35f;
        [SerializeField] private SoundData hum;
        [SerializeField] private SoundData music;

        public IReadOnlyList<FeelReaction> Reactions => reactions;

        public float MaxShakeOffset => maxShakeOffset;

        public float MaxShakeDegrees => maxShakeDegrees;

        public float IntakeShake => intakeShake;

        public IReadOnlyList<AudioClip> Crunches => crunches;

        public float CrunchVolume => crunchVolume;

        public SoundData Hum => hum;

        public SoundData Music => music;
    }
}
