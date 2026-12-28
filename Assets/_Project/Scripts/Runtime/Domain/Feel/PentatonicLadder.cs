using System;

namespace _Project.Feel
{
    /// <summary>Obstacles cleared in a row climb a pentatonic scale; a pause starts the melody over.</summary>
    public sealed class PentatonicLadder
    {
        public const float ResetAfter = 1.5f;

        private static readonly int[] Semitones = { 0, 2, 4, 7, 9, 12, 14, 16, 19, 21, 24 };

        private float _sinceLast = ResetAfter;
        private int _step;

        public void Tick(float dt) => _sinceLast += dt;

        /// <summary>Pitch multiplier of the next note.</summary>
        public float Next()
        {
            _step = _sinceLast >= ResetAfter ? 0 : Math.Min(_step + 1, Semitones.Length - 1);
            _sinceLast = 0f;
            return (float)Math.Pow(2.0, Semitones[_step] / 12.0);
        }
    }
}
