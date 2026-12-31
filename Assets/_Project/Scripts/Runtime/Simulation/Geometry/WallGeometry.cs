using Unity.Mathematics;

namespace _Project.Simulation
{
    /// <summary>
    /// The only place that knows what "cannot pass through a wall" means.
    /// </summary>
    public static class WallGeometry
    {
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

        private static float2 Perpendicular(float2 axis) => new(-axis.y, axis.x);
    }
}
