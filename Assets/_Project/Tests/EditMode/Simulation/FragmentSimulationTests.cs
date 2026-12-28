using _Project.Simulation;
using NUnit.Framework;
using Unity.Mathematics;
using UnityEngine;

namespace _Project.Tests
{
    public sealed class FragmentSimulationTests
    {
        private const float Dt = 1f / 60f;

        private FragmentSimulation _simulation;
        private WallField _walls;

        [SetUp]
        public void SetUp()
        {
            _simulation = new FragmentSimulation(64, 4);
            _walls = new WallField();
        }

        [TearDown]
        public void TearDown()
        {
            _simulation.Dispose();
            _walls.Dispose();
        }

        [Test]
        public void Step_WholeObstacleInTheField_IsAbsorbedWithoutLoss()
        {
            Assert.That(_simulation.TrySpawn(Row(16), 0, At(0f, 2.5f), out int owner), Is.True);
            int captured = 0;
            int absorbed = 0;

            for (int i = 0; i < 180; i++)
            {
                StepResult result = Step(float2.zero, balloon: new float2(0f, -50f));
                captured += result.Captured;
                absorbed += result.Absorbed;
            }

            Assert.That(captured, Is.EqualTo(16));
            Assert.That(absorbed, Is.EqualTo(16));
            Assert.That(_simulation.Tally(owner).Alive, Is.Zero);
            Assert.That(_simulation.Tally(owner).IsFullyAbsorbed, Is.True);
        }

        [Test]
        public void Step_FieldTouchesPart_OnlyThatPartIsTornOff()
        {
            _simulation.TrySpawn(Row(16), 0, At(5f, 0f), out int owner);
            Step(float2.zero, balloon: new float2(0f, -50f));

            OwnerTally tally = _simulation.Tally(owner);
            Assert.That(tally.Bitten, Is.True);
            Assert.That(tally.Attached, Is.InRange(1, 15));
            Assert.That(_simulation.IsAttached(owner, 0), Is.False);
            Assert.That(_simulation.IsAttached(owner, 15), Is.True);
        }

        [Test]
        public void Step_AttachedFragmentOnTheBalloon_IsAHit()
        {
            _simulation.TrySpawn(Row(1), 0, At(0f, 20f), out _);
            Assert.That(Step(float2.zero, balloon: new float2(-1.95f, 20f)).BalloonHit, Is.True);
        }

        [Test]
        public void Step_CommittedFragmentOnTheBalloon_IsNotAHit()
        {
            // The hole covers the balloon: everything that arrives here is already swallowed.
            _simulation.TrySpawn(Row(4), 0, At(4.2f, 0f), out int owner);

            for (int i = 0; i < 120; i++)
            {
                StepResult result = Step(float2.zero, balloon: float2.zero);
                Assert.That(result.BalloonHit, Is.False, $"step {i}");
            }

            Assert.That(_simulation.Tally(owner).IsFullyAbsorbed, Is.True);
        }

        [Test]
        public void Step_ObstacleLeftBehind_IsNotCountedAsAbsorbed()
        {
            _simulation.TrySpawn(Row(4), 0, At(0f, -40f), out int owner);
            Step(float2.zero, balloon: new float2(0f, 50f));
            Assert.That(_simulation.Tally(owner).Alive, Is.Zero);
            Assert.That(_simulation.Tally(owner).IsFullyAbsorbed, Is.False);
        }

        [Test]
        public void TrySpawn_BufferIsFull_ReturnsFalseAndWorksAfterDespawn()
        {
            Assert.That(_simulation.TrySpawn(Row(40), 0, At(0f, 9f), out int first), Is.True);
            Assert.That(_simulation.TrySpawn(Row(40), 0, At(0f, 9f), out _), Is.False);
            _simulation.Despawn(first);
            Assert.That(_simulation.TrySpawn(Row(40), 0, At(0f, 9f), out _), Is.True);
        }

        private static FragmentSeed[] Row(int count)
        {
            var seeds = new FragmentSeed[count];

            for (int i = 0; i < count; i++)
            {
                seeds[i] = new FragmentSeed
                {
                    LocalPosition = new Vector2(i * 0.26f - 2f, 0f),
                    Size = Vector2.one * 0.26f,
                    Mesh = -1,
                    Cell = new Vector2Int(i, 0),
                };
            }

            return seeds;
        }

        [Test]
        public void Step_AboveCeiling_TearsNothing()
        {
            _simulation.TrySpawn(Row(1), 0, At(0f, 101f), out int owner);
            Step(new float2(0f, 99.5f), balloon: new float2(0f, -50f));
            Assert.That(_simulation.Tally(owner).IsTouched, Is.False);
        }

        private static BodyPose At(float x, float y) => new() { Position = new float2(x, y) };

        private StepResult Step(float2 hole, float2 balloon)
        {
            var input = new StepInput
            {
                Hole = new HoleField { Center = hole, FieldRadius = 4f, DiscRadius = 1.2f, Strength = 1f, Ceiling = 100f },
                Balloon = new BalloonShape
                {
                    Envelope = balloon, EnvelopeRadius = 0.4f, Basket = balloon - new float2(0f, 0.7f), BasketRadius = 0.15f,
                },
                LostBelow = -20f,
                DeltaTime = Dt,
            };
            return _simulation.Step(input, FragmentSettings.Default, _walls.Walls);
        }
    }
}
