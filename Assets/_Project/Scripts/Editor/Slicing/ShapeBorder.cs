using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace _Project.Editor.Slicing
{
    /// <summary>
    /// Border of a triangulated flat shape with the normals of its side wall. Smooth where the outline is round, sharp
    /// at real corners. The whole model and the fragments take normals from here, so they are lit the same.
    /// </summary>
    public sealed class ShapeBorder
    {
        private const float SharpCorner = 0.77f;
        private const float Precision = 1e4f;

        private readonly List<Segment> _segments = new();

        public ShapeBorder(IReadOnlyList<Vector2> vertices, IReadOnlyList<int> triangles)
        {
            Dictionary<(Vector2Int, Vector2Int), (Vector2 A, Vector2 B)> open = FindOpenEdges(vertices, triangles);
            ILookup<Vector2Int, Vector2> normalsAt = open.Values
                .SelectMany(edge => new[] { (At: Key(edge.A), Edge: edge), (At: Key(edge.B), Edge: edge) })
                .ToLookup(end => end.At, end => Outwards(end.Edge.A, end.Edge.B));

            foreach ((Vector2 a, Vector2 b) in open.Values)
            {
                Vector2 own = Outwards(a, b);
                _segments.Add(new Segment(a, b, Smooth(own, normalsAt[Key(a)]), Smooth(own, normalsAt[Key(b)])));
            }
        }

        public IReadOnlyList<Segment> Segments => _segments;

        /// <summary>Normals of a part of the border.</summary>
        public (Vector2 A, Vector2 B) NormalsOf(Vector2 a, Vector2 b)
        {
            Vector2 middle = (a + b) * 0.5f;
            Segment owner = _segments.OrderBy(segment => segment.DistanceTo(middle)).First();
            return (owner.NormalAt(a), owner.NormalAt(b));
        }

        /// <summary>Outer normal of an edge of a counter-clockwise polygon.</summary>
        public static Vector2 Outwards(Vector2 a, Vector2 b) => new Vector2(b.y - a.y, a.x - b.x).normalized;

        private static Dictionary<(Vector2Int, Vector2Int), (Vector2, Vector2)> FindOpenEdges(
            IReadOnlyList<Vector2> vertices, IReadOnlyList<int> triangles)
        {
            var open = new Dictionary<(Vector2Int, Vector2Int), (Vector2, Vector2)>();

            for (int i = 0; i < triangles.Count; i += 3)
            {
                Vector2[] corners = { vertices[triangles[i]], vertices[triangles[i + 1]], vertices[triangles[i + 2]] };

                if (PolygonClipper.Area(corners) < 0f)
                {
                    (corners[1], corners[2]) = (corners[2], corners[1]);
                }

                for (int side = 0; side < 3; side++)
                {
                    Vector2 a = corners[side];
                    Vector2 b = corners[(side + 1) % 3];

                    // An edge that two triangles share is inside the shape.
                    if (!open.Remove((Key(b), Key(a))))
                    {
                        open[(Key(a), Key(b))] = (a, b);
                    }
                }
            }

            return open;
        }

        private static Vector2 Smooth(Vector2 own, IEnumerable<Vector2> all) =>
            all.Where(other => Vector2.Dot(own, other) > SharpCorner).Aggregate(Vector2.zero, (a, b) => a + b).normalized;

        private static Vector2Int Key(Vector2 point) => Vector2Int.RoundToInt(point * Precision);

        public readonly struct Segment
        {
            public readonly Vector2 A;
            public readonly Vector2 B;
            private readonly Vector2 _normalA;
            private readonly Vector2 _normalB;

            public Segment(Vector2 a, Vector2 b, Vector2 normalA, Vector2 normalB)
            {
                A = a;
                B = b;
                _normalA = normalA;
                _normalB = normalB;
            }

            public Vector2 NormalAt(Vector2 point) =>
                Vector2.Lerp(_normalA, _normalB, Vector2.Dot(point - A, B - A) / (B - A).sqrMagnitude).normalized;

            public float DistanceTo(Vector2 point)
            {
                float t = Mathf.Clamp01(Vector2.Dot(point - A, B - A) / (B - A).sqrMagnitude);
                return Vector2.Distance(point, Vector2.Lerp(A, B, t));
            }
        }
    }
}
