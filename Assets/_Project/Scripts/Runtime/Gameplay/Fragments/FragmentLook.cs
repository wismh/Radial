using _Project.Simulation;
using Unity.Mathematics;

namespace _Project.Fragments
{
    /// <summary>How a fragment looks in its current state: shape on the screen and shade.</summary>
    public struct FragmentLook
    {
        // Neighbours overlap by a hair, otherwise the background shines through the seams of a bitten obstacle.
        private const float SeamOverlap = 0.012f;

        private const float StretchFrom = 4f;
        private const float StretchTo = 16f;
        private const float MaxStretch = 0.4f;
        private const float ShadeSpread = 0.07f;
        private const float ShadeFadeIn = 0.15f;

        public float2 Position;

        /// <summary>Rotation, scale and stretch.</summary>
        public float2x2 Basis;

        /// <summary>0 is white matter, 1 is the colour of the core.</summary>
        public float Darkness;
        public float Alpha;
        public float Brightness;

        public static FragmentLook Of(in Fragment fragment)
        {
            math.sincos(fragment.Rotation, out float sin, out float cos);
            var basis = new float2x2(cos, -sin, sin, cos);
            var look = new FragmentLook
            {
                Position = fragment.Position,
                Alpha = 1f,
                Brightness = 1f,
            };

            if (fragment.State == FragmentState.Attached)
            {
                look.Basis = basis * (1f + SeamOverlap);
                return look;
            }

            look.Basis = math.mul(Stretch(fragment.Velocity), basis) * fragment.Scale;

            if (fragment.State == FragmentState.Pulled)
            {
                look.Brightness = 1f - ShadeSpread * fragment.Variation * math.saturate(fragment.Age / ShadeFadeIn);
            }
            else
            {
                float swallowed = math.saturate((1f - fragment.Scale) / 0.8f);
                look.Darkness = math.smoothstep(0f, 1f, swallowed);
                look.Alpha = 1f - swallowed * swallowed * 0.5f;
            }

            return look;
        }

        /// <summary>Longer along the way, thinner across it.</summary>
        private static float2x2 Stretch(float2 velocity)
        {
            float speed = math.length(velocity);
            float amount = math.saturate((speed - StretchFrom) / (StretchTo - StretchFrom)) * MaxStretch;

            if (amount <= 0f)
            {
                return float2x2.identity;
            }

            float2 d = velocity / speed;
            float along = 1f + amount;
            float across = 1f / math.sqrt(along);
            float delta = along - across;
            return new float2x2(
                across + delta * d.x * d.x, delta * d.x * d.y,
                delta * d.x * d.y, across + delta * d.y * d.y);
        }
    }
}
