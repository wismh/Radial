namespace _Project.Levels
{
    /// <summary>
    /// How a kinematic obstacle moves. Amplitude is in units for slides and in degrees for a pendulum; a rotating
    /// obstacle turns by 360 degrees per period, the sign of the amplitude picks the direction.
    /// </summary>
    public sealed class MotionDefinition
    {
        public static readonly MotionDefinition None = new(MotionType.None, 0f, 1f);

        public MotionDefinition(MotionType type, float amplitude, float period)
        {
            Type = type;
            Amplitude = amplitude;
            Period = period;
        }

        public MotionType Type { get; }

        public float Amplitude { get; }

        public float Period { get; }
    }
}
