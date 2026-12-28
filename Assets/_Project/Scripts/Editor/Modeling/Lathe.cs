using System;
using System.Collections.Generic;
using UnityEngine;

namespace _Project.Editor.Modeling
{
    /// <summary>Bodies of revolution: the envelope of the balloon, clouds and the funnel of the hole.</summary>
    public static class Lathe
    {
        /// <param name="profile">
        /// Radius and height. A profile that goes up is seen from outside, one that goes down from inside.
        /// </param>
        /// <param name="color">Colour of a sector.</param>
        public static void Turn(
            MeshBuilder builder, IReadOnlyList<Vector2> profile, int sectors, Func<int, Color32> color)
        {
            // The last rings come first: the funnel is drawn without depth, from its core to the rim.
            for (int ring = profile.Count - 2; ring >= 0; ring--)
            {
                Vector2 lowNormal = NormalAt(profile, ring);
                Vector2 highNormal = NormalAt(profile, ring + 1);

                for (int sector = 0; sector < sectors; sector++)
                {
                    float from = sector * 2f * Mathf.PI / sectors;
                    float to = (sector + 1) * 2f * Mathf.PI / sectors;
                    builder.AddQuad(
                        new[]
                        {
                            Around(profile[ring], from), Around(profile[ring + 1], from),
                            Around(profile[ring + 1], to), Around(profile[ring], to),
                        },
                        new[]
                        {
                            Around(lowNormal, from), Around(highNormal, from),
                            Around(highNormal, to), Around(lowNormal, to),
                        },
                        color(sector));
                }
            }
        }

        /// <summary>Smooth curve through the points.</summary>
        public static List<Vector2> Smooth(IReadOnlyList<Vector2> points, int steps)
        {
            var result = new List<Vector2>();

            for (int i = 0; i < points.Count - 1; i++)
            {
                Vector2 before = points[Mathf.Max(i - 1, 0)];
                Vector2 after = points[Mathf.Min(i + 2, points.Count - 1)];

                for (int step = 0; step < steps; step++)
                {
                    float t = step / (float)steps;
                    Vector2 point = 0.5f * (2f * points[i]
                        + (points[i + 1] - before) * t
                        + (2f * before - 5f * points[i] + 4f * points[i + 1] - after) * (t * t)
                        + (3f * points[i] - before - 3f * points[i + 1] + after) * (t * t * t));
                    result.Add(new Vector2(Mathf.Max(point.x, 0f), point.y));
                }
            }

            result.Add(points[points.Count - 1]);
            return result;
        }

        private static Vector2 NormalAt(IReadOnlyList<Vector2> profile, int index)
        {
            Vector2 along = profile[Mathf.Min(index + 1, profile.Count - 1)] - profile[Mathf.Max(index - 1, 0)];
            return new Vector2(along.y, -along.x).normalized;
        }

        private static Vector3 Around(Vector2 point, float angle) =>
            new(point.x * Mathf.Cos(angle), point.y, point.x * Mathf.Sin(angle));
    }
}
