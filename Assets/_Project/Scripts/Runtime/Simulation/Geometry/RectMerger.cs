using System.Collections.Generic;
using UnityEngine;

namespace _Project.Simulation
{
    /// <summary>
    /// Covers the filled cells of a grid with as few rectangles as a greedy pass finds. A bitten obstacle gets its
    /// collider from here.
    /// </summary>
    public static class RectMerger
    {
        /// <param name="cells">Row by row, bottom row first. Used cells are cleared.</param>
        /// <param name="result">Filled with rectangles in cells.</param>
        public static void Merge(bool[] cells, Vector2Int grid, List<RectInt> result)
        {
            result.Clear();

            for (int y = 0; y < grid.y; y++)
            {
                for (int x = 0; x < grid.x; x++)
                {
                    if (!cells[y * grid.x + x])
                    {
                        continue;
                    }

                    int width = 1;

                    while (x + width < grid.x && cells[y * grid.x + x + width])
                    {
                        width++;
                    }

                    int height = 1;

                    while (y + height < grid.y && IsRowFilled(cells, grid.x, x, y + height, width))
                    {
                        height++;
                    }

                    var rect = new RectInt(x, y, width, height);
                    Erase(cells, grid.x, rect);
                    result.Add(rect);
                }
            }
        }

        private static bool IsRowFilled(bool[] cells, int columns, int x, int y, int width)
        {
            for (int i = 0; i < width; i++)
            {
                if (!cells[y * columns + x + i])
                {
                    return false;
                }
            }

            return true;
        }

        private static void Erase(bool[] cells, int columns, RectInt rect)
        {
            for (int y = rect.yMin; y < rect.yMax; y++)
            {
                for (int x = rect.xMin; x < rect.xMax; x++)
                {
                    cells[y * columns + x] = false;
                }
            }
        }
    }
}
