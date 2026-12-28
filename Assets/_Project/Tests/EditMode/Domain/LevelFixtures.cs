using System.Collections.Generic;
using System.Linq;
using _Project.Levels;

namespace _Project.Tests
{
    /// <summary>Small library of blocks for tests that must not depend on the real content.</summary>
    internal static class LevelFixtures
    {
        public static BlockDefinition Block(
            string id = "block",
            Difficulty difficulty = Difficulty.Easy,
            float height = 10f,
            WallDefinition[] walls = null,
            ObstacleDefinition[] obstacles = null)
        {
            return new BlockDefinition(
                id,
                difficulty,
                height,
                walls ?? new WallDefinition[0],
                obstacles ?? new[] { new ObstacleDefinition("box", new Point2(0f, 5f)) });
        }

        public static Content Library() => new()
        {
            Blocks = new[]
            {
                Block("e1"), Block("e2"), Block("e3"),
                Block("m1", Difficulty.Medium), Block("m2", Difficulty.Medium), Block("m3", Difficulty.Medium),
                Block("h1", Difficulty.Hard), Block("h2", Difficulty.Hard),
            },
            Templates = new[]
            {
                new LevelTemplate("wave", new[] { Difficulty.Easy, Difficulty.Medium, Difficulty.Easy }),
                new LevelTemplate(
                    "climb", new[] { Difficulty.Easy, Difficulty.Medium, Difficulty.Hard, Difficulty.Medium }),
            },
            Campaign = new Campaign(new IReadOnlyList<string>[] { new[] { "e1", "m1" }, new[] { "h1" } }),
        };

        public static string[] Ids(LevelPlan plan) => plan.Blocks.Select(placed => placed.Block.Id).ToArray();

        internal sealed class Content : ILevelContent
        {
            public IReadOnlyList<BlockDefinition> Blocks { get; set; }

            public IReadOnlyList<LevelTemplate> Templates { get; set; }

            public Campaign Campaign { get; set; }
        }

        /// <summary>Knows one shape: a "box" of 1x1 with 16 fragments.</summary>
        internal sealed class BoxShapes : IShapeLibrary
        {
            public bool TryGetFootprint(string shapeId, out ShapeFootprint footprint)
            {
                Point2[] box = ConvexGeometry.Rectangle(new Point2(1f, 1f));
                footprint = shapeId == "box" ? new ShapeFootprint(new[] { box }, 16) : null;
                return footprint != null;
            }
        }
    }
}
