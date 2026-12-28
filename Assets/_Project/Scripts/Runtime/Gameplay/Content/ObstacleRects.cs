using System;
using System.Collections.Generic;
using _Project.Simulation;
using UnityEngine;

namespace _Project.Content
{
    /// <summary>Rectangles that cover what is left of a shape.</summary>
    public static class ObstacleRects
    {
        /// <param name="isKept">Takes the index of a seed.</param>
        public static List<RectInt> FromSeeds(IReadOnlyList<FragmentSeed> seeds, Vector2Int grid, Func<int, bool> isKept)
        {
            var cells = new bool[grid.x * grid.y];
            var rects = new List<RectInt>();

            for (int i = 0; i < seeds.Count; i++)
            {
                Vector2Int cell = seeds[i].Cell;
                cells[cell.y * grid.x + cell.x] = isKept(i);
            }

            RectMerger.Merge(cells, grid, rects);
            return rects;
        }

        /// <summary>Corners in the space of the shape, counter-clockwise.</summary>
        public static Vector2[] ToCorners(RectInt rect, Vector2 origin, Vector2 cellSize)
        {
            Vector2 min = origin + Vector2.Scale(rect.min, cellSize);
            Vector2 max = origin + Vector2.Scale(rect.max, cellSize);
            return new[] { min, new Vector2(max.x, min.y), max, new Vector2(min.x, max.y) };
        }
    }
}
