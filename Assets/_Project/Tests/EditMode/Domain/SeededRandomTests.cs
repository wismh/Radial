using System.Linq;
using _Project.Levels;
using NUnit.Framework;

namespace _Project.Tests
{
    public sealed class SeededRandomTests
    {
        [Test]
        public void Next_KnownSeed_ReturnsPinnedSequence()
        {
            // Levels are built from this sequence: if it changes, every generated level changes.
            var random = new SeededRandom(7);
            int[] actual = Enumerable.Range(0, 8).Select(_ => random.Next(100)).ToArray();
            Assert.That(actual, Is.EqualTo(new[] { 80, 35, 71, 89, 49, 80, 12, 14 }));
        }

        [Test]
        public void Next_AnySeed_StaysInRange()
        {
            for (int seed = -50; seed < 50; seed++)
            {
                var random = new SeededRandom(seed);

                for (int i = 0; i < 100; i++)
                {
                    Assert.That(random.Next(5), Is.InRange(0, 4));
                }
            }
        }

        [Test]
        public void Next_NeighbourSeeds_StartDifferently()
        {
            int distinct = Enumerable.Range(0, 64).Select(seed => new SeededRandom(seed).Next(1000)).Distinct().Count();
            Assert.That(distinct, Is.GreaterThan(55));
        }
    }
}
