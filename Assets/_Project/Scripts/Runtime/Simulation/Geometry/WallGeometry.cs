using Unity.Collections;
using Unity.Mathematics;

namespace _Project.Simulation
{
    /// <summary>
    /// The only place that knows what "cannot pass through a wall" means. The hole and every fragment go through it,
    /// so the rule cannot differ between them.
    /// </summary>
    public static class WallGeometry
    {
        /// <summary>
        /// A circle sinks by at most half of a wall per step, so it is always pushed back to the side it came from.
        /// </summary>
        public const float MaxStep = 0.15f;

        private const int CornerIterations = 4;

        /// <summary>Pushes a circle out of one wall. Returns false when they do not touch.</summary>
        public static bool Resolve(ref float2 position, float radius, in WallSegment wall, out float2 normal)
        {
            float2 offset = position - wall.Center;
            var local = new float2(math.dot(offset, wall.Axis), math.dot(offset, Perpendicular(wall.Axis)));
            float2 nearest = math.clamp(local, -wall.HalfSize, wall.HalfSize);
            float2 away = local - nearest;
            float distanceSq = math.lengthsq(away);

            if (distanceSq >= radius * radius)
            {
                normal = default;
                return false;
            }

            float2 localNormal;
            float push;

            if (distanceSq > 1e-10f)
            {
                float distance = math.sqrt(distanceSq);
                localNormal = away / distance;
                push = radius - distance;
            }
            else
            {
                // The centre is inside the wall: leave through the closest side.
                float2 depth = wall.HalfSize - math.abs(local);
                bool alongX = depth.x < depth.y;
                localNormal = alongX
                    ? new float2(local.x < 0f ? -1f : 1f, 0f)
                    : new float2(0f, local.y < 0f ? -1f : 1f);
                push = radius + (alongX ? depth.x : depth.y);
            }

            normal = wall.Axis * localNormal.x + Perpendicular(wall.Axis) * localNormal.y;
            position += normal * push;
            return true;
        }

        /// <summary>
        /// Moves a circle by delta and slides it along the walls it meets. The way is cut into short steps, so even
        /// the fastest swipe cannot jump over a wall.
        /// </summary>
        /// <returns>Sum of the normals of all touched walls, zero when the way was free.</returns>
        public static float2 Move(
            ref float2 position, float2 delta, float radius, NativeArray<WallSegment>.ReadOnly walls)
        {
            int steps = math.max(1, (int)math.ceil(math.length(delta) / MaxStep));
            float2 step = delta / steps;
            float2 contact = float2.zero;

            for (int i = 0; i < steps; i++)
            {
                position += step;
                contact += ResolveAll(ref position, radius, walls);
            }

            return contact;
        }

        private static float2 ResolveAll(ref float2 position, float radius, NativeArray<WallSegment>.ReadOnly walls)
        {
            float2 contact = float2.zero;

            for (int iteration = 0; iteration < CornerIterations; iteration++)
            {
                bool touched = false;

                for (int i = 0; i < walls.Length; i++)
                {
                    if (Resolve(ref position, radius, walls[i], out float2 normal))
                    {
                        touched = true;
                        contact += normal;
                    }
                }

                if (!touched)
                {
                    break;
                }
            }

            return contact;
        }

        private static float2 Perpendicular(float2 axis) => new(-axis.y, axis.x);
    }
}
