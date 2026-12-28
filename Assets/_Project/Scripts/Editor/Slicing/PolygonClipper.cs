using System.Collections.Generic;
using UnityEngine;

namespace _Project.Editor.Slicing
{
    /// <summary>Sutherland-Hodgman clipping of a convex polygon by an axis-aligned rectangle.</summary>
    public static class PolygonClipper
    {
        public static List<Vector2> Clip(IReadOnlyList<Vector2> polygon, Rect rect)
        {
            List<Vector2> result = ClipSide(polygon, Vector2.right, rect.xMin);
            result = ClipSide(result, Vector2.left, -rect.xMax);
            result = ClipSide(result, Vector2.up, rect.yMin);
            return ClipSide(result, Vector2.down, -rect.yMax);
        }

        /// <summary>Signed area, positive for counter-clockwise polygons.</summary>
        public static float Area(IReadOnlyList<Vector2> polygon)
        {
            float doubled = 0f;

            for (int i = 0; i < polygon.Count; i++)
            {
                Vector2 a = polygon[i];
                Vector2 b = polygon[(i + 1) % polygon.Count];
                doubled += a.x * b.y - a.y * b.x;
            }

            return doubled * 0.5f;
        }

        /// <summary>Keeps the part where dot(point, inwards) is at least the limit.</summary>
        private static List<Vector2> ClipSide(IReadOnlyList<Vector2> polygon, Vector2 inwards, float limit)
        {
            var result = new List<Vector2>(polygon.Count + 1);

            for (int i = 0; i < polygon.Count; i++)
            {
                Vector2 from = polygon[i];
                Vector2 to = polygon[(i + 1) % polygon.Count];
                float fromDepth = Vector2.Dot(from, inwards) - limit;
                float toDepth = Vector2.Dot(to, inwards) - limit;

                if (fromDepth >= 0f)
                {
                    result.Add(from);
                }

                if (fromDepth > 0f && toDepth < 0f || fromDepth < 0f && toDepth > 0f)
                {
                    result.Add(Vector2.Lerp(from, to, fromDepth / (fromDepth - toDepth)));
                }
            }

            return result;
        }
    }
}
