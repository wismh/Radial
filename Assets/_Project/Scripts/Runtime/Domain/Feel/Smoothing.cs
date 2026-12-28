using System;

namespace _Project.Feel
{
    /// <summary>Exponential smoothing that gives the same curve at any frame rate.</summary>
    public static class Smoothing
    {
        public static float Factor(float dt, float timeConstant) => 1f - (float)Math.Exp(-dt / timeConstant);

        public static float Towards(float current, float target, float dt, float timeConstant) =>
            current + (target - current) * Factor(dt, timeConstant);
    }
}
