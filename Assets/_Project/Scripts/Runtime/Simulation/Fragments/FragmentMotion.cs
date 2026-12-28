using Unity.Collections;
using Unity.Mathematics;

namespace _Project.Simulation
{
    /// <summary>
    /// Rules of fragment movement. A fragment is never tied to the hole or to the finger: the hole only accelerates it
    /// towards its current centre, and the collected velocity makes the fragment overshoot and turn in an arc.
    /// </summary>
    public static class FragmentMotion
    {
        private const float CommittedDrag = 9f;
        private const float CommittedPull = 1.6f;
        private const float CoreShare = 0.22f;
        private const float SmallestScale = 0.2f;

        // A swallowed fragment shrinks for a while even if it hits the core at once, otherwise it just blinks out.
        private const float ShortestSwallow = 0.6f;

        // Torn fragments still feel the hole a little outside the ring. Without it a sharp turn would throw off
        // half of the stream.
        private const float GripReach = 1.35f;

        public static void Step(
            ref Fragment fragment,
            in BodyPose body,
            in HoleField hole,
            in FragmentSettings settings,
            NativeArray<WallSegment>.ReadOnly walls,
            float lostBelow,
            float dt)
        {
            fragment.JustCaptured = false;
            fragment.Age += dt;

            switch (fragment.State)
            {
                case FragmentState.Attached:
                    Carry(ref fragment, body);
                    TryCapture(ref fragment, body, hole, settings);
                    break;
                case FragmentState.Pulled:
                    Pull(ref fragment, hole, settings, dt);
                    Collide(ref fragment, settings, walls);
                    TryCommit(ref fragment, hole);
                    break;
                case FragmentState.Committed:
                    Swallow(ref fragment, hole, settings, dt);
                    return;
                default:
                    return;
            }

            if (fragment.Position.y < lostBelow)
            {
                fragment.State = FragmentState.Lost;
            }
        }

        /// <summary>Acceleration a fragment feels at a point.</summary>
        public static float2 Acceleration(
            float2 position, float variation, in HoleField hole, in FragmentSettings settings)
        {
            float2 toHole = hole.Center - position;
            float distance = math.length(toHole);

            float grip = math.saturate((GripReach - distance / hole.FieldRadius) / (GripReach - 1f));

            if (distance < 1e-4f || grip <= 0f)
            {
                return float2.zero;
            }

            float2 direction = toHole / distance;
            float near = math.saturate(1f - distance / hole.FieldRadius);
            float pull = math.lerp(settings.PullEdge, settings.PullCore, near * near);
            pull *= 1f + (variation * 2f - 1f) * settings.PullSpread;
            float2 sideways = new float2(-direction.y, direction.x) * (settings.Swirl * near);
            return (direction * pull + sideways) * (hole.Strength * grip);
        }

        private static void Carry(ref Fragment fragment, in BodyPose body)
        {
            fragment.Position = body.TransformPoint(fragment.LocalPosition);
            fragment.Rotation = body.Rotation;
        }

        private static void TryCapture(
            ref Fragment fragment, in BodyPose body, in HoleField hole, in FragmentSettings settings)
        {
            bool inside = math.distancesq(fragment.Position, hole.Center) < hole.FieldRadius * hole.FieldRadius;

            if (!inside || fragment.Position.y > hole.Ceiling || hole.Strength <= 0f)
            {
                return;
            }

            fragment.State = FragmentState.Pulled;
            fragment.JustCaptured = true;
            fragment.Age = 0f;
            fragment.CapturedAt = fragment.Position;
            fragment.Velocity = body.VelocityAt(fragment.Position);
            fragment.Spin = body.AngularVelocity
                + math.radians(settings.MaxSpin) * (math.frac(fragment.Variation * 7.31f) * 2f - 1f);
        }

        private static void Pull(ref Fragment fragment, in HoleField hole, in FragmentSettings settings, float dt)
        {
            float2 acceleration = Acceleration(fragment.Position, fragment.Variation, hole, settings);
            float2 velocity = (fragment.Velocity + acceleration * dt) * math.exp(-settings.Drag * dt);
            float speed = math.length(velocity);

            if (speed > settings.MaxSpeed)
            {
                velocity *= settings.MaxSpeed / speed;
            }

            fragment.Velocity = velocity;
            fragment.Position += velocity * dt;
            fragment.Rotation += fragment.Spin * dt;
        }

        private static void Collide(
            ref Fragment fragment, in FragmentSettings settings, NativeArray<WallSegment>.ReadOnly walls)
        {
            float radius = math.cmin(fragment.Size) * 0.5f;

            for (int i = 0; i < walls.Length; i++)
            {
                if (!WallGeometry.Resolve(ref fragment.Position, radius, walls[i], out float2 normal))
                {
                    continue;
                }

                float into = math.dot(fragment.Velocity, normal);

                if (into < 0f)
                {
                    fragment.Velocity -= normal * (into * (1f + settings.WallBounce));
                }
            }
        }

        private static void TryCommit(ref Fragment fragment, in HoleField hole)
        {
            bool crossedRim = math.distancesq(fragment.Position, hole.Center) < hole.DiscRadius * hole.DiscRadius;

            if (crossedRim && hole.Strength > 0f)
            {
                fragment.State = FragmentState.Committed;
                fragment.Age = 0f;
            }
        }

        private static void Swallow(ref Fragment fragment, in HoleField hole, in FragmentSettings settings, float dt)
        {
            float2 toHole = hole.Center - fragment.Position;
            float2 sideways = new float2(-toHole.y, toHole.x) * 0.6f;
            float2 acceleration = (toHole + sideways) * (settings.PullCore * CommittedPull);
            fragment.Velocity = (fragment.Velocity + acceleration * dt) * math.exp(-CommittedDrag * dt);
            fragment.Position += fragment.Velocity * dt;
            fragment.Rotation += fragment.Spin * 3f * dt;

            float swallowed = math.saturate(fragment.Age / settings.SwallowTime);
            fragment.Scale = math.lerp(1f, SmallestScale, swallowed);

            bool atCore = swallowed > ShortestSwallow && math.length(toHole) < hole.DiscRadius * CoreShare;

            if (atCore || swallowed >= 1f)
            {
                fragment.State = FragmentState.Absorbed;
            }
        }
    }
}
