using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace _Project.Editor.Slicing
{
    /// <summary>Source of a primitive shape: its outline and the convex parts of its collider.</summary>
    public sealed class ShapeRecipe
    {
        private const int CornerSegments = 4;
        private const int CircleSegments = 48;
        private const int CircleColliderCorners = 16;

        // A real half sphere would hang over its own collider when seen from above.
        private const float DomeShare = 0.4f;

        public string Id;
        public Vector2[] Outline;
        public Vector2[][] Parts;
        public float CircleRadius;
        public Dome Dome = Dome.Flat;

        public static ShapeRecipe Box(string id, float width, float height, float corner = 0.05f)
        {
            Vector2[] box = Corners(new Rect(-width / 2f, -height / 2f, width, height));
            return new ShapeRecipe { Id = id, Outline = Round(box, corner), Parts = new[] { box } };
        }

        public static ShapeRecipe Circle(string id, float radius) => new()
        {
            Id = id,
            Outline = Regular(CircleSegments, radius, 0f),
            Parts = new[] { Regular(CircleColliderCorners, radius, 0f) },
            CircleRadius = radius,
            Dome = new Dome(Vector2.zero, radius, radius * DomeShare),
        };

        /// <summary>Regular polygon with a corner pointing up.</summary>
        public static ShapeRecipe Polygon(string id, int corners, float radius, float corner = 0.04f)
        {
            Vector2[] points = Regular(corners, radius, 90f);
            return new ShapeRecipe { Id = id, Outline = Round(points, corner), Parts = new[] { points } };
        }

        public static ShapeRecipe Cross(string id, float size, float arm)
        {
            float s = size / 2f;
            float a = arm / 2f;
            var outline = new Vector2[]
            {
                new(-a, -s), new(a, -s), new(a, -a), new(s, -a), new(s, a), new(a, a),
                new(a, s), new(-a, s), new(-a, a), new(-s, a), new(-s, -a), new(-a, -a),
            };
            return new ShapeRecipe
            {
                Id = id,
                Outline = Round(outline, 0.05f),
                Parts = new[]
                {
                    Corners(new Rect(-a, -s, arm, size)),
                    Corners(new Rect(-s, -a, s - a, arm)),
                    Corners(new Rect(a, -a, s - a, arm)),
                },
            };
        }

        /// <summary>A square bracket that opens to the right.</summary>
        public static ShapeRecipe Bracket(string id, float width, float height, float thickness)
        {
            float x = width / 2f;
            float y = height / 2f;
            float t = thickness;
            var outline = new Vector2[]
            {
                new(-x, -y), new(x, -y), new(x, -y + t), new(-x + t, -y + t),
                new(-x + t, y - t), new(x, y - t), new(x, y), new(-x, y),
            };
            return new ShapeRecipe
            {
                Id = id,
                Outline = Round(outline, 0.05f),
                Parts = new[]
                {
                    Corners(new Rect(-x, -y, t, height)),
                    Corners(new Rect(-x + t, -y, width - t, t)),
                    Corners(new Rect(-x + t, y - t, width - t, t)),
                },
            };
        }

        private static Vector2[] Corners(Rect rect) => new Vector2[]
        {
            new(rect.xMin, rect.yMin), new(rect.xMax, rect.yMin), new(rect.xMax, rect.yMax), new(rect.xMin, rect.yMax),
        };

        private static Vector2[] Regular(int corners, float radius, float startDegrees)
        {
            return Enumerable.Range(0, corners)
                .Select(i => (startDegrees + 360f * i / corners) * Mathf.Deg2Rad)
                .Select(angle => new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius)
                .ToArray();
        }

        /// <summary>Replaces outer corners with small arcs; inner corners stay sharp.</summary>
        private static Vector2[] Round(Vector2[] outline, float radius)
        {
            var result = new List<Vector2>();

            for (int i = 0; i < outline.Length; i++)
            {
                Vector2 corner = outline[i];
                Vector2 toPrevious = (outline[(i + outline.Length - 1) % outline.Length] - corner).normalized;
                Vector2 toNext = (outline[(i + 1) % outline.Length] - corner).normalized;
                bool isOuter = toPrevious.x * toNext.y - toPrevious.y * toNext.x < 0f;

                if (!isOuter || radius <= 0f)
                {
                    result.Add(corner);
                    continue;
                }

                for (int step = 0; step <= CornerSegments; step++)
                {
                    float t = step / (float)CornerSegments;
                    Vector2 a = Vector2.Lerp(corner + toPrevious * radius, corner, t);
                    Vector2 b = Vector2.Lerp(corner, corner + toNext * radius, t);
                    result.Add(Vector2.Lerp(a, b, t));
                }
            }

            return result.ToArray();
        }
    }
}
