using System;
using System.Collections.Generic;
using System.Linq;

namespace _Project.Levels
{
    /// <summary>
    /// Rules a block must follow. Returns every problem at once instead of throwing: the same list is shown by the
    /// editor menu, by the tests and on loading.
    /// </summary>
    public sealed class BlockValidator
    {
        public const int MaxFragments = 1600;

        /// <summary>Fragments may sink into a wall for one step; a thinner wall would let the fastest ones out behind it.</summary>
        public const float MinWallThickness = 0.3f;

        private const float SideOverhang = 0.35f;
        private const float OverlapSlack = 0.02f;

        private readonly IShapeLibrary _shapes;

        public BlockValidator(IShapeLibrary shapes) => _shapes = shapes;

        public IReadOnlyList<string> Validate(BlockDefinition block)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(block.Id))
            {
                errors.Add("id is empty");
            }

            if (block.Height <= 0f)
            {
                errors.Add("height must be positive");
                return errors;
            }

            if (block.Obstacles.Count == 0)
            {
                errors.Add("no obstacles");
            }

            ValidateWalls(block, errors);
            ValidateObstacles(block, errors);
            return errors;
        }

        private static void ValidateWalls(BlockDefinition block, List<string> errors)
        {
            for (int i = 0; i < block.Walls.Count; i++)
            {
                if (Math.Min(block.Walls[i].Size.X, block.Walls[i].Size.Y) < MinWallThickness)
                {
                    errors.Add($"walls[{i}]: thinner than {MinWallThickness:0.0} units");
                    return;
                }
            }

            if (!HolePassage.Exists(block.Walls, block.Height))
            {
                errors.Add($"dark walls leave no passage of {HolePassage.MinWidth:0.0} units for the hole");
            }
        }

        private void ValidateObstacles(BlockDefinition block, List<string> errors)
        {
            var bodies = new List<(string Name, Point2[][] Parts)>();
            int fragments = 0;

            for (int i = 0; i < block.Obstacles.Count; i++)
            {
                ObstacleDefinition obstacle = block.Obstacles[i];
                string name = $"obstacles[{i}] '{obstacle.ShapeId}'";

                if (obstacle.Motion.Period <= 0f)
                {
                    errors.Add($"{name}: motion period must be positive");
                }

                if (obstacle.ShapeId == null || !_shapes.TryGetFootprint(obstacle.ShapeId, out ShapeFootprint shape))
                {
                    errors.Add($"{name}: unknown shape");
                    continue;
                }

                fragments += shape.FragmentCount;
                Point2[][] parts = shape.Parts
                    .Select(part => ConvexGeometry.Place(part, obstacle.Position, obstacle.Rotation))
                    .ToArray();
                ValidateBounds(block, name, parts, errors);
                bodies.Add((name, parts));
            }

            if (fragments > MaxFragments)
            {
                errors.Add($"{fragments} fragments, the limit is {MaxFragments}");
            }

            for (int i = 0; i < block.Walls.Count; i++)
            {
                WallDefinition wall = block.Walls[i];
                Point2[] polygon = ConvexGeometry.Place(ConvexGeometry.Rectangle(wall.Size), wall.Center, wall.Rotation);
                bodies.Add(($"walls[{i}]", new[] { polygon }));
            }

            ValidateOverlaps(bodies, block.Obstacles.Count, errors);
        }

        private static void ValidateBounds(BlockDefinition block, string name, Point2[][] parts, List<string> errors)
        {
            const float side = PlayField.HalfWidth + SideOverhang;
            Point2[] points = parts.SelectMany(part => part).ToArray();

            if (points.Any(point => Math.Abs(point.X) > side))
            {
                errors.Add($"{name}: sticks out of the field sideways");
            }

            if (points.Any(point => point.Y < -OverlapSlack || point.Y > block.Height + OverlapSlack))
            {
                errors.Add($"{name}: sticks out of the block height");
            }
        }

        /// <summary>Walls come last in the list and may overlap each other: a funnel is built of them.</summary>
        private static void ValidateOverlaps(
            List<(string Name, Point2[][] Parts)> bodies, int obstacleCount, List<string> errors)
        {
            for (int i = 0; i < Math.Min(obstacleCount, bodies.Count); i++)
            {
                for (int j = i + 1; j < bodies.Count; j++)
                {
                    bool overlap = bodies[i].Parts.Any(
                        a => bodies[j].Parts.Any(b => ConvexGeometry.Overlap(a, b, OverlapSlack)));

                    if (overlap)
                    {
                        errors.Add($"{bodies[i].Name} overlaps {bodies[j].Name}");
                    }
                }
            }
        }
    }
}
