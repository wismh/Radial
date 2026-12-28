using System.Linq;
using _Project.Levels;
using NUnit.Framework;

namespace _Project.Tests
{
    public sealed class LevelSourceTests
    {
        private readonly LevelFixtures.Content _content = LevelFixtures.Library();

        [Test]
        public void Build_SameIndexTwice_GivesSameCombination()
        {
            var source = new GeneratedLevelSource(_content);

            for (int level = 0; level < 30; level++)
            {
                Assert.That(LevelFixtures.Ids(source.Build(level)), Is.EqualTo(LevelFixtures.Ids(source.Build(level))));
            }
        }

        [Test]
        public void Build_DifferentIndices_GivesDifferentCombinations()
        {
            var source = new GeneratedLevelSource(_content);
            int distinct = Enumerable.Range(3, 20)
                .Select(level => string.Join(",", LevelFixtures.Ids(source.Build(level))))
                .Distinct()
                .Count();
            Assert.That(distinct, Is.EqualTo(20));
        }

        [Test]
        public void Build_ContentInAnotherOrder_GivesSameCombination()
        {
            LevelFixtures.Content shuffled = LevelFixtures.Library();
            shuffled.Blocks = shuffled.Blocks.Reverse().ToArray();
            Assert.That(
                LevelFixtures.Ids(new GeneratedLevelSource(shuffled).Build(5)),
                Is.EqualTo(LevelFixtures.Ids(new GeneratedLevelSource(_content).Build(5))));
        }

        [Test]
        public void Build_AnyIndex_FollowsWholeTemplates()
        {
            var source = new GeneratedLevelSource(_content);
            string[] patterns = _content.Templates
                .Select(template => string.Concat(template.Steps.Select(step => step.ToString()[0])))
                .ToArray();

            for (int level = 0; level < 40; level++)
            {
                string left = string.Concat(source.Build(level).Blocks.Select(b => b.Block.Difficulty.ToString()[0]));
                Assert.That(IsMadeOf(left, patterns), Is.True, $"level {level}: {left}");
            }
        }

        [Test]
        public void Build_AnyIndex_NeverRepeatsBlockInARow()
        {
            var source = new GeneratedLevelSource(_content);

            for (int level = 0; level < 40; level++)
            {
                string[] ids = LevelFixtures.Ids(source.Build(level));

                for (int i = 1; i < ids.Length; i++)
                {
                    Assert.That(ids[i], Is.Not.EqualTo(ids[i - 1]), $"level {level}");
                }
            }
        }

        [TestCase(0, 150f)]
        [TestCase(4, 170f)]
        [TestCase(100, 220f)]
        public void Build_AnyIndex_IsAsLongAsTargetPlusOneBlockAtMost(int level, float target)
        {
            LevelPlan plan = new GeneratedLevelSource(_content).Build(level);
            Assert.That(GeneratedLevelSource.TargetLength(level), Is.EqualTo(target));
            Assert.That(plan.Length, Is.InRange(target, target + 10f + LevelPlan.Gap));
        }

        [Test]
        public void Sequence_CampaignIsOver_ContinuesWithGenerated()
        {
            var generated = new GeneratedLevelSource(_content);
            var sequence = new LevelSequence(new CampaignLevelSource(_content), generated);
            Assert.That(LevelFixtures.Ids(sequence.Build(0)), Is.EqualTo(new[] { "e1", "m1" }));
            Assert.That(LevelFixtures.Ids(sequence.Build(1)), Is.EqualTo(new[] { "h1" }));
            Assert.That(LevelFixtures.Ids(sequence.Build(2)), Is.EqualTo(LevelFixtures.Ids(generated.Build(2))));
        }

        [Test]
        public void Plan_StacksBlocksWithGap()
        {
            var plan = new LevelPlan(0, new[] { LevelFixtures.Block(height: 4f), LevelFixtures.Block(height: 6f) });
            Assert.That(plan.Blocks[0].Bottom, Is.EqualTo(0f));
            Assert.That(plan.Blocks[1].Bottom, Is.EqualTo(4f + LevelPlan.Gap));
            Assert.That(plan.Length, Is.EqualTo(10f + 2f * LevelPlan.Gap));
        }

        /// <summary>The last template may be cut where the level is long enough.</summary>
        private static bool IsMadeOf(string text, string[] patterns)
        {
            return text.Length == 0 || patterns.Any(pattern =>
                pattern.StartsWith(text) || text.StartsWith(pattern) && IsMadeOf(text.Substring(pattern.Length), patterns));
        }
    }
}
