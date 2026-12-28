using System.Collections.Generic;
using System.Linq;

namespace _Project.Levels
{
    /// <summary>
    /// Can the hole travel from the bottom of a block to its top between the dark walls? Walls push the hole off
    /// the screen, so a block without a passage is an unfair loss. Flood fill over possible hole centres.
    /// </summary>
    public static class HolePassage
    {
        public const float MinWidth = 2.8f;

        private const float CellSize = 0.1f;

        public static bool Exists(IReadOnlyList<WallDefinition> walls, float height)
        {
            int columns = (int)(PlayField.Width / CellSize) + 1;
            int rows = (int)(height / CellSize) + 1;
            Point2[][] polygons = walls
                .Select(wall => ConvexGeometry.Place(ConvexGeometry.Rectangle(wall.Size), wall.Center, wall.Rotation))
                .ToArray();

            var visited = new bool[columns * rows];
            var queue = new Queue<int>();

            for (int column = 0; column < columns; column++)
            {
                TryVisit(column, 0);
            }

            while (queue.Count > 0)
            {
                int index = queue.Dequeue();
                int column = index % columns;
                int row = index / columns;

                if (row == rows - 1)
                {
                    return true;
                }

                TryVisit(column - 1, row);
                TryVisit(column + 1, row);
                TryVisit(column, row - 1);
                TryVisit(column, row + 1);
            }

            return false;

            void TryVisit(int column, int row)
            {
                bool outside = column < 0 || column >= columns || row < 0 || row >= rows;

                if (outside || visited[row * columns + column])
                {
                    return;
                }

                visited[row * columns + column] = true;
                var center = new Point2(column * CellSize - PlayField.HalfWidth, row * CellSize);

                if (polygons.All(polygon => ConvexGeometry.Distance(polygon, center) >= MinWidth * 0.5f))
                {
                    queue.Enqueue(row * columns + column);
                }
            }
        }
    }
}
