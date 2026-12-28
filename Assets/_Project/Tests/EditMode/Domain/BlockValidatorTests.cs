using System.Collections.Generic;
using _Project.Levels;
using NUnit.Framework;

namespace _Project.Tests
{
    public sealed class BlockValidatorTests
    {
        private readonly BlockValidator _validator = new(new LevelFixtures.BoxShapes());

        [Test]
        public void Validate_GoodBlock_HasNoErrors()
        {
            Assert.That(_validator.Validate(LevelFixtures.Block()), Is.Empty);
        }

        [Test]
        public void Validate_UnknownShape_IsReported()
        {
            AssertError(With(new ObstacleDefinition("banana", new Point2(0f, 5f))), "unknown shape");
        }

        [Test]
        public void Validate_EmptyId_IsReported() => AssertError(LevelFixtures.Block(id: " "), "id is empty");

        [Test]
        public void Validate_NoHeight_IsReported() => AssertError(LevelFixtures.Block(height: 0f), "height");

        [Test]
        public void Validate_NoObstacles_IsReported() => AssertError(With(), "no obstacles");

        [Test]
        public void Validate_ObstacleOutsideSideways_IsReported()
        {
            AssertError(With(new ObstacleDefinition("box", new Point2(5.2f, 5f))), "sideways");
        }

        [Test]
        public void Validate_ObstacleAboveBlock_IsReported()
        {
            AssertError(With(new ObstacleDefinition("box", new Point2(0f, 9.8f))), "block height");
        }

        [Test]
        public void Validate_OverlappingObstacles_AreReported()
        {
            AssertError(
                With(new ObstacleDefinition("box", new Point2(0f, 5f)), new ObstacleDefinition("box", new Point2(0.6f, 5.6f))),
                "overlaps");
        }

        [Test]
        public void Validate_TouchingObstacles_AreFine()
        {
            BlockDefinition block = With(
                new ObstacleDefinition("box", new Point2(0f, 5f)), new ObstacleDefinition("box", new Point2(1f, 5f)));
            Assert.That(_validator.Validate(block), Is.Empty);
        }

        [Test]
        public void Validate_ObstacleInsideWall_IsReported()
        {
            BlockDefinition block = LevelFixtures.Block(
                walls: new[] { new WallDefinition(new Point2(0f, 5f), new Point2(0.4f, 2f), 30f) });
            AssertError(block, "overlaps walls[0]");
        }

        [Test]
        public void Validate_TooManyFragments_IsReported()
        {
            var obstacles = new List<ObstacleDefinition>();

            for (int i = 0; i <= BlockValidator.MaxFragments / 16; i++)
            {
                obstacles.Add(new ObstacleDefinition("box", new Point2(i % 9 - 4f, 1f + i / 9 * 1.01f)));
            }

            AssertError(LevelFixtures.Block(height: 30f, obstacles: obstacles.ToArray()), "the limit is");
        }

        [Test]
        public void Validate_ThinWall_IsReported()
        {
            BlockDefinition block = LevelFixtures.Block(
                walls: new[] { new WallDefinition(new Point2(-4f, 5f), new Point2(0.1f, 2f), 0f) });
            AssertError(block, "thinner");
        }

        [Test]
        public void Validate_ZeroPeriod_IsReported()
        {
            var still = new MotionDefinition(MotionType.SlideX, 1f, 0f);
            AssertError(With(new ObstacleDefinition("box", new Point2(0f, 5f), motion: still)), "period");
        }

        [TestCase(2.6f, false)]
        [TestCase(3.0f, true)]
        public void HolePassage_GapBetweenWalls_IsCheckedAgainstMinimum(float gap, bool passable)
        {
            // Two walls close the whole width except for the gap in the middle.
            float width = 6f;
            var walls = new[]
            {
                new WallDefinition(new Point2(-(gap + width) / 2f, 5f), new Point2(width, 0.4f), 0f),
                new WallDefinition(new Point2((gap + width) / 2f, 5f), new Point2(width, 0.4f), 0f),
            };
            Assert.That(HolePassage.Exists(walls, 10f), Is.EqualTo(passable));
        }

        [Test]
        public void HolePassage_ZigZag_IsFound()
        {
            var walls = new[]
            {
                new WallDefinition(new Point2(-2f, 3f), new Point2(6f, 0.4f), 0f),
                new WallDefinition(new Point2(2f, 7f), new Point2(6f, 0.4f), 0f),
            };
            Assert.That(HolePassage.Exists(walls, 10f), Is.True);
        }

        [Test]
        public void HolePassage_ZigZagTooTight_IsNotFound()
        {
            var walls = new[]
            {
                new WallDefinition(new Point2(-2f, 3f), new Point2(6f, 0.4f), 0f),
                new WallDefinition(new Point2(2f, 5f), new Point2(6f, 0.4f), 0f),
            };
            Assert.That(HolePassage.Exists(walls, 10f), Is.False);
        }

        [Test]
        public void ContentValidator_BrokenReferences_AreReported()
        {
            LevelFixtures.Content content = LevelFixtures.Library();
            content.Campaign = new Campaign(new IReadOnlyList<string>[] { new[] { "e1", "ghost" }, new string[0] });
            content.Blocks = new[] { LevelFixtures.Block("e1"), LevelFixtures.Block("e1") };

            string errors = string.Join("\n", new ContentValidator(_validator).Validate(content));

            Assert.That(errors, Does.Contain("unknown block 'ghost'"));
            Assert.That(errors, Does.Contain("level 2 is empty"));
            Assert.That(errors, Does.Contain("'e1' is used 2 times"));
            Assert.That(errors, Does.Contain("no Hard blocks"));
        }

        private static BlockDefinition With(params ObstacleDefinition[] obstacles) =>
            LevelFixtures.Block(obstacles: obstacles);

        private void AssertError(BlockDefinition block, string expected)
        {
            Assert.That(string.Join("\n", _validator.Validate(block)), Does.Contain(expected));
        }
    }
}
