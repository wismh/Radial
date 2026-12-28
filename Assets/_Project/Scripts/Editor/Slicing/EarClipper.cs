using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace _Project.Editor.Slicing
{
    /// <summary>Triangulates a simple counter-clockwise outline, concave ones too.</summary>
    public static class EarClipper
    {
        public static int[] Triangulate(IReadOnlyList<Vector2> outline)
        {
            List<int> left = Enumerable.Range(0, outline.Count).ToList();
            var triangles = new List<int>();

            while (left.Count > 3)
            {
                int ear = FindEar(outline, left);
                triangles.Add(left[(ear + left.Count - 1) % left.Count]);
                triangles.Add(left[ear]);
                triangles.Add(left[(ear + 1) % left.Count]);
                left.RemoveAt(ear);
            }

            triangles.AddRange(left);
            return triangles.ToArray();
        }

        private static int FindEar(IReadOnlyList<Vector2> outline, List<int> left)
        {
            for (int i = 0; i < left.Count; i++)
            {
                Vector2 a = outline[left[(i + left.Count - 1) % left.Count]];
                Vector2 b = outline[left[i]];
                Vector2 c = outline[left[(i + 1) % left.Count]];

                bool isEar = Cross(a, b, c) > 0f
                    && !left.Any(index => IsStrictlyInside(outline[index], a, b, c));

                if (isEar)
                {
                    return i;
                }
            }

            throw new System.ArgumentException("The outline crosses itself or is not counter-clockwise.");
        }

        private static bool IsStrictlyInside(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
        {
            bool isCorner = p == a || p == b || p == c;
            return !isCorner && Cross(a, b, p) >= 0f && Cross(b, c, p) >= 0f && Cross(c, a, p) >= 0f;
        }

        private static float Cross(Vector2 a, Vector2 b, Vector2 c) =>
            (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
    }
}
