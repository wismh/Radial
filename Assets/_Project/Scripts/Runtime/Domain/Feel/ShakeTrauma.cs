using System;

namespace _Project.Feel
{
    /// <summary>Events add trauma, it drains by itself; the shake grows with its square, so small hits stay small.</summary>
    public sealed class ShakeTrauma
    {
        public const float DecayPerSecond = 1.6f;

        public float Value { get; private set; }

        public float Strength => Value * Value;

        public void Add(float amount) => Value = Math.Clamp(Value + amount, 0f, 1f);

        public void Reset() => Value = 0f;

        public void Tick(float dt) => Value = Math.Max(0f, Value - DecayPerSecond * dt);
    }
}
