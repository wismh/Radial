using System.Collections.Generic;
using System.Linq;
using _Project.Content;
using _Project.Editor.Content;
using _Project.Editor.Slicing;
using _Project.Levels;
using _Project.Run;
using Newtonsoft.Json;
using NUnit.Framework;
using UnityEditor;

namespace _Project.Tests
{
    public sealed class LevelContentTests
    {
        [Test]
        public void Content_AllFiles_PassValidation()
        {
            Assert.That(string.Join("\n", ContentMenu.FindErrors()), Is.Empty);
        }

        [Test]
        public void Content_StaticAndGeneratedLevels_UseTheSameBlocks()
        {
            var content = new JsonLevelContent();
            var sequence = new LevelSequence(new CampaignLevelSource(content), new GeneratedLevelSource(content));
            var library = new HashSet<BlockDefinition>(content.Blocks);

            for (int level = 0; level < 40; level++)
            {
                Assert.That(sequence.Build(level).Blocks.All(placed => library.Contains(placed.Block)), Is.True);
            }
        }

        [Test]
        public void Content_EveryDifficulty_HasChoice()
        {
            ILookup<Difficulty, BlockDefinition> blocks = new JsonLevelContent().Blocks.ToLookup(b => b.Difficulty);
            Assert.That(blocks[Difficulty.Easy].Count(), Is.GreaterThanOrEqualTo(3));
            Assert.That(blocks[Difficulty.Medium].Count(), Is.GreaterThanOrEqualTo(3));
            Assert.That(blocks[Difficulty.Hard].Count(), Is.GreaterThanOrEqualTo(3));
        }

        [Test]
        public void Content_TallestScreen_FitsTheFragmentBuffer()
        {
            // 9:20 phone plus the part above the screen where the next block is already placed.
            const float window = 26f;
            var config = AssetDatabase.LoadAssetAtPath<GameplayConfig>("Assets/_Project/Configurations/GameplayConfig.asset");
            var shapes = AssetDatabase.LoadAssetAtPath<ShapeCatalog>(ShapeBaker.CatalogPath);
            var content = new JsonLevelContent();
            var sequence = new LevelSequence(new CampaignLevelSource(content), new GeneratedLevelSource(content));

            for (int level = 0; level < 60; level++)
            {
                IReadOnlyList<PlacedBlock> blocks = sequence.Build(level).Blocks;

                foreach (PlacedBlock first in blocks)
                {
                    ObstacleDefinition[] visible = blocks
                        .Where(b => b.Bottom >= first.Bottom && b.Bottom < first.Bottom + first.Block.Height + window)
                        .SelectMany(b => b.Block.Obstacles)
                        .ToArray();
                    int fragments = visible.Sum(obstacle => shapes.Get(obstacle.ShapeId).Fragments.Count);
                    Assert.That(visible.Length, Is.LessThanOrEqualTo(config.ObstacleCapacity), $"level {level}");
                    Assert.That(fragments, Is.LessThanOrEqualTo(config.FragmentCapacity), $"level {level}");
                }
            }
        }

        [Test]
        public void ParseBlock_Repeat_MakesShiftedRows()
        {
            BlockDefinition block = LevelJson.ParseBlock(@"{ ""id"": ""b"", ""difficulty"": ""hard"", ""height"": 5,
                ""obstacles"": [{ ""shape"": ""hex"", ""pos"": [-1, 1], ""repeat"":
                    { ""columns"": 3, ""rows"": 2, ""step"": [2, 1.5], ""shift"": 1 } }] }");

            Assert.That(block.Difficulty, Is.EqualTo(Difficulty.Hard));
            Assert.That(block.Obstacles.Count, Is.EqualTo(6));
            Assert.That(block.Obstacles[2].Position.X, Is.EqualTo(3f));
            Assert.That(block.Obstacles[3].Position.X, Is.EqualTo(0f));
            Assert.That(block.Obstacles[3].Position.Y, Is.EqualTo(2.5f));
        }

        [Test]
        public void ParseBlock_AllFields_AreRead()
        {
            BlockDefinition block = LevelJson.ParseBlock(@"{ ""id"": ""b"", ""difficulty"": ""easy"", ""height"": 5,
                ""walls"": [{ ""pos"": [1, 2], ""size"": [0.4, 3], ""rot"": 15 }],
                ""obstacles"": [{ ""shape"": ""tile"", ""pos"": [0, 1], ""rot"": 30, ""body"": ""dynamic"", ""gravity"": 0.5,
                    ""motion"": { ""type"": ""slideX"", ""amplitude"": 2, ""period"": 3 },
                    ""activate"": { ""when"": ""onTouched"", ""value"": 1 } }] }");
            ObstacleDefinition obstacle = block.Obstacles[0];

            Assert.That(block.Walls[0].Rotation, Is.EqualTo(15f));
            Assert.That(obstacle.Body, Is.EqualTo(BodyKind.Dynamic));
            Assert.That(obstacle.Gravity, Is.EqualTo(0.5f));
            Assert.That(obstacle.Motion.Type, Is.EqualTo(MotionType.SlideX));
            Assert.That(obstacle.Activation.Type, Is.EqualTo(ActivationType.OnTouched));
        }

        [TestCase(@"{ ""id"": ""b"", ""difficulty"": ""easy"", ""height"": 5, ""obstacles"": [], ""colour"": 1 }")]
        [TestCase(@"{ ""id"": ""b"", ""difficulty"": ""brutal"", ""height"": 5, ""obstacles"": [] }")]
        [TestCase(@"{ ""id"": ""b"", ""difficulty"": ""easy"", ""obstacles"": [] }")]
        public void ParseBlock_TypoOrMissingField_Throws(string json)
        {
            Assert.Throws<JsonSerializationException>(() => LevelJson.ParseBlock(json));
        }
    }
}
