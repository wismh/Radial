using System.Diagnostics;
using _Project.Simulation;
using NUnit.Framework;
using Unity.Mathematics;
using Is = UnityEngine.TestTools.Constraints.Is;
using UnityEngine.TestTools.Constraints;

namespace _Project.Tests
{
    /// <summary>1500 moving fragments, the amount the design allows on the screen.</summary>
    public sealed class FragmentStressTests
    {
        private const int Count = 1500;

        private FragmentSimulation _simulation;
        private WallField _walls;

        [SetUp]
        public void SetUp()
        {
            _simulation = new FragmentSimulation(Count, 1);
            _walls = new WallField();
            var seeds = new FragmentSeed[Count];

            for (int i = 0; i < Count; i++)
            {
                seeds[i] = new FragmentSeed
                {
                    LocalPosition = new float2(i % 50 - 25f, i / 50 - 15f) * 0.15f,
                    Size = UnityEngine.Vector2.one * 0.27f,
                    Mesh = -1,
                };
            }

            _simulation.TrySpawn(seeds, 0, default, out _);
        }

        [TearDown]
        public void TearDown()
        {
            _simulation.Dispose();
            _walls.Dispose();
        }

        [Test]
        public void Step_ManyFragments_FitsTheFrame()
        {
            Step(0);
            var watch = Stopwatch.StartNew();

            for (int i = 1; i <= 120; i++)
            {
                Step(i);
            }

            // Two milliseconds of a 16 ms frame leave room for a phone that is several times slower.
            Assert.That(watch.Elapsed.TotalMilliseconds / 120, NUnit.Framework.Is.LessThan(2.0));
        }

        [Test]
        public void Step_ManyFragments_AllocatesNothing()
        {
            Step(0);
            Assert.That(() => Step(1), Is.Not.AllocatingGCMemory());
        }

        /// <summary>The hole runs in a figure of eight, like a hasty finger.</summary>
        private void Step(int frame)
        {
            float t = frame / 60f * 5f;
            var input = new StepInput
            {
                Hole = new HoleField
                {
                    Center = new float2(math.sin(t) * 3f, math.sin(t * 2f) * 2f + 6f),
                    FieldRadius = 20f,
                    DiscRadius = 0.1f,
                    Strength = 1f,
                    Ceiling = 100f,
                },
                Balloon = new BalloonShape { Envelope = new float2(0f, -50f), Basket = new float2(0f, -51f) },
                LostBelow = -100f,
                DeltaTime = 1f / 60f,
            };
            _simulation.Step(input, FragmentSettings.Default, _walls.Walls);
        }
    }
}
