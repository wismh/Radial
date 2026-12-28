using System.Collections.Generic;

namespace _Project.Levels
{
    /// <summary>
    /// Reusable piece of a level. X is measured from the screen centre, Y from the bottom of the block.
    /// </summary>
    public sealed class BlockDefinition
    {
        public BlockDefinition(
            string id,
            Difficulty difficulty,
            float height,
            IReadOnlyList<WallDefinition> walls,
            IReadOnlyList<ObstacleDefinition> obstacles)
        {
            Id = id;
            Difficulty = difficulty;
            Height = height;
            Walls = walls;
            Obstacles = obstacles;
        }

        public string Id { get; }

        public Difficulty Difficulty { get; }

        public float Height { get; }

        public IReadOnlyList<WallDefinition> Walls { get; }

        public IReadOnlyList<ObstacleDefinition> Obstacles { get; }
    }
}
