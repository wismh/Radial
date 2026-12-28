using System;

namespace _Project.Feel
{
    /// <summary>
    /// How hard the hole is feeding, 0..1. Sound, haptics, the hole and the camera all read this one value, so they
    /// swell together.
    /// </summary>
    public sealed class IntakeMeter
    {
        public const float FullRate = 250f;

        private const float RateTime = 0.1f;
        private const float RiseTime = 0.08f;
        private const float FallTime = 0.35f;

        private float _rate;

        public float Value { get; private set; }

        public void Reset()
        {
            _rate = 0f;
            Value = 0f;
        }

        public void Tick(float dt, int absorbed)
        {
            if (dt <= 0f)
            {
                return;
            }

            _rate = Smoothing.Towards(_rate, absorbed / dt, dt, RateTime);
            float target = Math.Min(_rate / FullRate, 1f);
            Value = Smoothing.Towards(Value, target, dt, target > Value ? RiseTime : FallTime);
        }
    }
}
