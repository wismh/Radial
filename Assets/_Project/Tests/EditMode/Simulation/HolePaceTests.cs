using System.Collections.Generic;
using _Project.Simulation;
using NUnit.Framework;
using Unity.Collections;
using Unity.Mathematics;

namespace _Project.Tests
{
    /// <summary>
    /// The skill of the game: how much of a block is eaten depends on how fast the hole passes it.
    /// </summary>
    public sealed class HolePaceTests
    {
        private const float Dt = 1f / 60f;
        private const float Cell = 0.27f;
        private const int Columns = 34;
        private const int Rows = 12;
        private const float SettleSeconds = 0.6f;

        private readonly Fragment[] _fragments = new Fragment[Columns * Rows];

        [TestCase(4f)]
        [TestCase(6f)]
        public void Pass_Slow_EatsEverythingItTore(float speed) => Assert.That(Pass(speed).Eaten, Is.EqualTo(1f));

        [TestCase(9f)]
        public void Pass_RightPace_EatsAlmostEverything(float speed) => Assert.That(Pass(speed).Eaten, Is.GreaterThan(0.9f));

        [TestCase(18f)]
        [TestCase(25f)]
        public void Pass_TooFast_OnlyNudgesTheMatter(float speed)
        {
            (float eaten, float medianWay, float fastest) = Pass(speed);
            Assert.That(eaten, Is.LessThan(0.4f));
            Assert.That(medianWay, Is.LessThan(3f), "left fragments must stay about where they were");
            Assert.That(fastest, Is.LessThan(0.5f), "nothing may still fly around");
        }

        /// <summary>The hole passes under a wide wall of cells once and leaves.</summary>
        private (float Eaten, float MedianWay, float Fastest) Pass(float speed)
        {
            using var walls = new NativeArray<WallSegment>(0, Allocator.Temp);

            for (int i = 0; i < _fragments.Length; i++)
            {
                _fragments[i] = new Fragment
                {
                    State = FragmentState.Attached,
                    LocalPosition = Home(i),
                    Size = Cell,
                    Scale = 1f,
                    Variation = math.frac(i * 0.618f),
                };
            }

            float way = 18f;
            int steps = (int)((way / speed + SettleSeconds) / Dt);

            for (int step = 0; step < steps; step++)
            {
                float travelled = step * Dt * speed;
                var hole = new HoleField
                {
                    Center = travelled < way ? new float2(travelled - way * 0.5f, -3f) : new float2(60f, 0f),
                    FieldRadius = HoleSettings.Default.FieldRadius,
                    DiscRadius = HoleSettings.Default.DiscRadius,
                    Ceiling = 100f,
                };

                for (int i = 0; i < _fragments.Length; i++)
                {
                    FragmentMotion.Step(
                        ref _fragments[i], default, hole, FragmentSettings.Default, walls.AsReadOnly(), -100f, Dt);
                }
            }

            return Measure();
        }

        private (float Eaten, float MedianWay, float Fastest) Measure()
        {
            int torn = 0;
            float fastest = 0f;
            var ways = new List<float>();

            for (int i = 0; i < _fragments.Length; i++)
            {
                Fragment fragment = _fragments[i];
                torn += fragment.State == FragmentState.Attached ? 0 : 1;

                if (fragment.State == FragmentState.Pulled)
                {
                    ways.Add(math.distance(fragment.Position, Home(i)));
                    fastest = math.max(fastest, math.length(fragment.Velocity));
                }
            }

            ways.Sort();
            float median = ways.Count > 0 ? ways[ways.Count / 2] : 0f;
            return ((torn - ways.Count) / (float)torn, median, fastest);
        }

        private static float2 Home(int index) =>
            new((index % Columns - Columns * 0.5f) * Cell, (index / Columns - Rows * 0.5f) * Cell);
    }
}
