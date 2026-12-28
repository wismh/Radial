using System;

namespace _Project.Levels
{
    /// <summary>Convex polygon helpers for block validation.</summary>
    public static class ConvexGeometry
    {
        public static Point2[] Place(Point2[] polygon, Point2 position, float degrees)
        {
            double radians = degrees * Math.PI / 180.0;
            float cos = (float)Math.Cos(radians);
            float sin = (float)Math.Sin(radians);
            var placed = new Point2[polygon.Length];

            for (int i = 0; i < polygon.Length; i++)
            {
                Point2 p = polygon[i];
                placed[i] = new Point2(position.X + p.X * cos - p.Y * sin, position.Y + p.X * sin + p.Y * cos);
            }

            return placed;
        }

        public static Point2[] Rectangle(Point2 size)
        {
            float x = size.X * 0.5f;
            float y = size.Y * 0.5f;
            return new[] { new Point2(-x, -y), new Point2(x, -y), new Point2(x, y), new Point2(-x, y) };
        }

        /// <summary>Separating axis test. Bodies that only touch, or sink by less than the slack, do not overlap.</summary>
        public static bool Overlap(Point2[] a, Point2[] b, float slack)
        {
            return !HasSeparatingEdge(a, b, slack) && !HasSeparatingEdge(b, a, slack);
        }

        /// <summary>Distance from a point to a polygon, 0 inside.</summary>
        public static float Distance(Point2[] polygon, Point2 point)
        {
            bool inside = true;
            float best = float.MaxValue;

            for (int i = 0; i < polygon.Length; i++)
            {
                Point2 from = polygon[i];
                Point2 to = polygon[(i + 1) % polygon.Length];
                float edgeX = to.X - from.X;
                float edgeY = to.Y - from.Y;
                float x = point.X - from.X;
                float y = point.Y - from.Y;
                inside &= edgeX * y - edgeY * x >= 0f;

                float along = Math.Clamp((x * edgeX + y * edgeY) / (edgeX * edgeX + edgeY * edgeY), 0f, 1f);
                float dx = x - edgeX * along;
                float dy = y - edgeY * along;
                best = Math.Min(best, (float)Math.Sqrt(dx * dx + dy * dy));
            }

            return inside ? 0f : best;
        }

        private static bool HasSeparatingEdge(Point2[] a, Point2[] b, float slack)
        {
            for (int i = 0; i < a.Length; i++)
            {
                Point2 from = a[i];
                Point2 to = a[(i + 1) % a.Length];
                float normalX = to.Y - from.Y;
                float normalY = from.X - to.X;
                float length = (float)Math.Sqrt(normalX * normalX + normalY * normalY);
                float nearest = float.MaxValue;

                foreach (Point2 p in b)
                {
                    nearest = Math.Min(nearest, ((p.X - from.X) * normalX + (p.Y - from.Y) * normalY) / length);
                }

                if (nearest >= -slack)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
