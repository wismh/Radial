using Unity.Mathematics;

namespace _Project.Simulation
{
    /// <summary>What fragments may not touch: the envelope and the basket.</summary>
    public struct BalloonShape
    {
        public float2 Envelope;
        public float EnvelopeRadius;
        public float2 Basket;
        public float BasketRadius;

        /// <summary>Gap between the balloon and a circle, negative when they overlap.</summary>
        public readonly float Distance(float2 point, float radius)
        {
            float envelope = math.distance(point, Envelope) - EnvelopeRadius;
            float basket = math.distance(point, Basket) - BasketRadius;
            return math.min(envelope, basket) - radius;
        }
    }
}
