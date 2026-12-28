using Unity.Mathematics;

namespace _Project.Simulation
{
    /// <summary>
    /// A torn fragment hops a little towards the player, tumbles and falls down the funnel when the hole has it.
    /// </summary>
    public static class TumbleMotion
    {
        /// <summary>The further from the plane of the rules, the less honest the picture.</summary>
        public const float MaxHop = 0.25f;

        private const float HopStiffness = 7f;
        private const float FallStiffness = 20f;
        private const float LoosenSeconds = 0.22f;
        private const float MaxSpin = 7f;
        private const float SwallowedSpin = 2f;

        // Fragments slide over the funnel, not inside its wall.
        private const float AboveFunnel = 0.8f;

        public static void Step(
            ref FragmentTumble tumble, in Fragment fragment, float2 hole, float discRadius, float dt)
        {
            if (fragment.State is FragmentState.None or FragmentState.Attached)
            {
                tumble = FragmentTumble.Still;
                return;
            }

            if (tumble.Looseness <= 0f)
            {
                Release(ref tumble, fragment.Variation);
            }

            bool isSwallowed = fragment.State != FragmentState.Pulled;
            float share = math.distance(fragment.Position, hole) / discRadius;
            float target = isSwallowed ? FunnelShape.DepthAt(share) * AboveFunnel : 0f;
            Settle(ref tumble, target, isSwallowed ? FallStiffness : HopStiffness, dt);

            tumble.Looseness = math.min(1f, tumble.Looseness + dt / LoosenSeconds);
            float3 turn = tumble.Spin * (tumble.Looseness * (isSwallowed ? SwallowedSpin : 1f) * dt);
            float angle = math.length(turn);

            if (angle > 1e-6f)
            {
                tumble.Rotation = math.normalize(
                    math.mul(quaternion.AxisAngle(turn / angle, angle), tumble.Rotation));
            }
        }

        private static void Release(ref FragmentTumble tumble, float variation)
        {
            float3 random = math.frac(variation * new float3(13.7f, 29.3f, 53.9f));
            tumble.Spin = (random * 2f - 1f) * MaxSpin;

            // The peak of a critically damped hop is velocity / (stiffness * e).
            tumble.DepthVelocity = -MaxHop * math.lerp(0.4f, 1f, random.z) * HopStiffness * math.E;
            tumble.Looseness = 1e-4f;
        }

        /// <summary>Critically damped spring, exact for any step.</summary>
        private static void Settle(ref FragmentTumble tumble, float target, float stiffness, float dt)
        {
            float offset = tumble.Depth - target;
            float drive = tumble.DepthVelocity + stiffness * offset;
            float decay = math.exp(-stiffness * dt);
            tumble.Depth = target + (offset + drive * dt) * decay;
            tumble.DepthVelocity = (tumble.DepthVelocity - stiffness * drive * dt) * decay;
        }
    }
}
