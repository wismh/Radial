using _Project.Simulation;
using Unity.Mathematics;

namespace _Project.Fragments
{
    /// <summary>How a fragment looks in its current state: turn, stretch and shade.</summary>
    public struct MatterLook
    {
        // Neighbours overlap by a hair, otherwise the background shines through the seams of a bitten obstacle.
        private const float SeamOverlap = 0.012f;

        private const float StretchFrom = 4f;
        private const float StretchTo = 16f;
        private const float MaxStretch = 0.4f;
        private const float ShadeSpread = 0.07f;
        private const float ShadeFadeIn = 0.15f;

        /// <summary>Rotation, scale and stretch of the front layer.</summary>
        public float3x3 Front;

        /// <summary>The same for the layer behind it: it tumbles the other way.</summary>
        public float3x3 Back;

        /// <summary>0 is white matter, 1 is the colour of the core.</summary>
        public float Darkness;
        public float Brightness;

        public static MatterLook Of(in Fragment fragment, in FragmentTumble tumble)
        {
            quaternion flat = quaternion.RotateZ(fragment.Rotation);
            var look = new MatterLook { Brightness = 1f };

            if (fragment.State == FragmentState.Attached)
            {
                look.Front = math.mul(
                    new float3x3(flat), float3x3.Scale(1f + SeamOverlap, 1f + SeamOverlap, 1f));
                look.Back = look.Front;
                return look;
            }

            float3x3 stretch = Stretch(fragment.Velocity) * fragment.Scale;
            float4 turn = tumble.Rotation.value;
            var mirrored = new quaternion(-turn.x, -turn.y, turn.z, turn.w);
            look.Front = math.mul(stretch, new float3x3(math.mul(tumble.Rotation, flat)));
            look.Back = math.mul(stretch, new float3x3(math.mul(mirrored, flat)));

            if (fragment.State == FragmentState.Pulled)
            {
                look.Brightness = 1f - ShadeSpread * fragment.Variation * math.saturate(fragment.Age / ShadeFadeIn);
            }
            else
            {
                look.Darkness = math.smoothstep(0f, 1f, math.saturate((1f - fragment.Scale) / 0.8f));
            }

            return look;
        }

        /// <summary>Longer along the way, thinner across it.</summary>
        private static float3x3 Stretch(float2 velocity)
        {
            float speed = math.length(velocity);
            float amount = math.saturate((speed - StretchFrom) / (StretchTo - StretchFrom)) * MaxStretch;

            if (amount <= 0f)
            {
                return float3x3.identity;
            }

            float2 d = velocity / speed;
            float along = 1f + amount;
            float across = 1f / math.sqrt(along);
            float delta = along - across;
            return new float3x3(
                across + delta * d.x * d.x, delta * d.x * d.y, 0f,
                delta * d.x * d.y, across + delta * d.y * d.y, 0f,
                0f, 0f, across);
        }
    }
}
