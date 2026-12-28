using System;

namespace _Project.Levels
{
    /// <summary>Motion as a function of time. Every curve starts at zero, so activation never makes a body jump.</summary>
    public static class MotionCurve
    {
        public static MotionOffset Evaluate(MotionDefinition motion, float time)
        {
            float turns = time / motion.Period;
            float wave = motion.Amplitude * (float)Math.Sin(turns * 2.0 * Math.PI);

            return motion.Type switch
            {
                MotionType.SlideX => new MotionOffset(wave, 0f, 0f),
                MotionType.SlideY => new MotionOffset(0f, wave, 0f),
                MotionType.Pendulum => new MotionOffset(0f, 0f, wave),
                MotionType.Rotate => new MotionOffset(0f, 0f, 360f * turns * Math.Sign(motion.Amplitude)),
                _ => default,
            };
        }
    }
}
