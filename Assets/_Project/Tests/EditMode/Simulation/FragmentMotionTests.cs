using _Project.Simulation;
using NUnit.Framework;
using Unity.Collections;
using Unity.Mathematics;

namespace _Project.Tests
{
    public sealed class FragmentMotionTests
    {
        private const float Dt = 1f / 60f;

        private static readonly FragmentSettings Settings = FragmentSettings.Default;

        private NativeArray<WallSegment> _walls;

        [SetUp]
        public void SetUp() => _walls = new NativeArray<WallSegment>(0, Allocator.Persistent);

        [TearDown]
        public void TearDown() => _walls.Dispose();

        [Test]
        public void Acceleration_HoleMoved_PointsToItsCurrentCentre()
        {
            FragmentSettings noSwirl = Settings;
            noSwirl.Swirl = 0f;

            foreach (float2 center in new[] { new float2(2f, 0f), new float2(-1f, 2f), new float2(0f, -3f) })
            {
                float2 pull = FragmentMotion.Acceleration(float2.zero, 0.5f, Hole(center), noSwirl);
                Assert.That(math.dot(math.normalize(pull), math.normalize(center)), Is.EqualTo(1f).Within(1e-4f));
            }
        }

        [Test]
        public void Acceleration_CloserToTheHole_IsStronger()
        {
            float edge = math.length(FragmentMotion.Acceleration(new float2(3.9f, 0f), 0.5f, Hole(0f), Settings));
            float core = math.length(FragmentMotion.Acceleration(new float2(0.5f, 0f), 0.5f, Hole(0f), Settings));
            Assert.That(edge, Is.EqualTo(Settings.PullEdge).Within(2f));
            Assert.That(core, Is.GreaterThan(edge * 2f));
        }

        [Test]
        public void Acceleration_OutsideTheField_IsZero()
        {
            float2 pull = FragmentMotion.Acceleration(new float2(5.5f, 0f), 0.5f, Hole(0f), Settings);
            Assert.That(math.length(pull), Is.Zero);
        }

        /// <summary>
        /// The main requirement of the task: when the hole turns back, fragments bend their way gradually.
        /// </summary>
        [Test]
        public void Step_HoleTurnsBackAtOnce_VelocityTurnsGradually()
        {
            Fragment fragment = Pulled(new float2(0f, 0f), new float2(9f, 0f));
            float strongest = Settings.PullCore * (1f + Settings.PullSpread) + Settings.Swirl;
            bool turned = false;
            int steps = 0;

            while (!turned && steps < 120)
            {
                float2 before = fragment.Velocity;
                Step(ref fragment, Hole(new float2(-3f, 1f)));
                float change = math.length(fragment.Velocity - before);
                float allowed = strongest * Dt + math.length(before) * (1f - math.exp(-Settings.Drag * Dt));
                Assert.That(change, Is.LessThanOrEqualTo(allowed + 1e-3f), $"step {steps}");
                turned = fragment.Velocity.x < 0f;
                steps++;
            }

            Assert.That(turned, Is.True, "the fragment must come back to the hole");
            Assert.That(steps, Is.GreaterThan(6), "a turn within a tenth of a second looks like a rail");
        }

        [Test]
        public void Step_HoleTurnsBack_FragmentOvershootsFirst()
        {
            Fragment fragment = Pulled(float2.zero, new float2(9f, 0f));

            for (int i = 0; i < 6; i++)
            {
                Step(ref fragment, Hole(new float2(-3f, 0f)));
            }

            Assert.That(fragment.Position.x, Is.GreaterThan(0.4f));
        }

        [Test]
        public void Step_AnyPull_SpeedStaysBelowLimit()
        {
            Fragment fragment = Pulled(new float2(1.6f, 0f), new float2(100f, 0f));
            Step(ref fragment, Hole(0f));
            Assert.That(math.length(fragment.Velocity), Is.LessThanOrEqualTo(Settings.MaxSpeed + 1e-3f));
        }

        [Test]
        public void Step_FromFieldEdge_ReachesTheRimAsFastAsInTheVideo()
        {
            Fragment fragment = Pulled(new float2(0f, 3.95f), float2.zero);
            float time = 0f;

            while (fragment.State == FragmentState.Pulled && time < 2f)
            {
                Step(ref fragment, Hole(0f));
                time += Dt;
            }

            Assert.That(time, Is.InRange(0.3f, 0.55f));
        }

        [Test]
        public void Step_AttachedInsideField_IsTornOffWithVelocityOfItsBody()
        {
            Fragment fragment = Attached(new float2(1f, 0f));
            var body = new BodyPose { Position = new float2(0f, 3f), Velocity = new float2(0f, -2f), AngularVelocity = 1f };
            Step(ref fragment, Hole(0f), body);

            Assert.That(fragment.State, Is.EqualTo(FragmentState.Pulled));
            Assert.That(fragment.JustCaptured, Is.True);
            Assert.That(fragment.Position, Is.EqualTo(new float2(1f, 3f)));
            Assert.That(fragment.Velocity.x, Is.EqualTo(0f).Within(1e-4f));
            Assert.That(fragment.Velocity.y, Is.EqualTo(-1f).Within(1e-4f));
        }

        [Test]
        public void Step_AttachedOutsideField_FollowsItsBody()
        {
            Fragment fragment = Attached(new float2(1f, 0f));
            var body = new BodyPose { Position = new float2(0f, 9f), Rotation = math.PI / 2f };
            Step(ref fragment, Hole(0f), body);

            Assert.That(fragment.State, Is.EqualTo(FragmentState.Attached));
            Assert.That(math.distance(fragment.Position, new float2(0f, 10f)), Is.LessThan(1e-4f));
        }

        [Test]
        public void Step_HoleLeft_FragmentDriftsAndNeverReturnsToItsBody()
        {
            Fragment fragment = Pulled(float2.zero, new float2(5f, 0f));

            for (int i = 0; i < 240; i++)
            {
                Step(ref fragment, Hole(new float2(50f, 50f)));
            }

            Assert.That(fragment.State, Is.EqualTo(FragmentState.Pulled));
            Assert.That(fragment.IsDangerous, Is.True);
            Assert.That(fragment.Position.x, Is.GreaterThan(2f));
            Assert.That(math.length(fragment.Velocity), Is.LessThan(0.1f));
        }

        [Test]
        public void Step_Committed_IsHarmlessAndGoneInTimeEvenIfTheHoleRunsAway()
        {
            Fragment fragment = Pulled(new float2(1.21f, 0f), new float2(-9f, 0f));
            Step(ref fragment, Hole(0f));
            Assert.That(fragment.State, Is.EqualTo(FragmentState.Committed));
            Assert.That(fragment.IsDangerous, Is.False);

            float time = 0f;

            while (fragment.State == FragmentState.Committed && time < 1f)
            {
                time += Dt;
                Step(ref fragment, Hole(new float2(18f * time, 0f)));
            }

            Assert.That(fragment.State, Is.EqualTo(FragmentState.Absorbed));
            Assert.That(time, Is.LessThanOrEqualTo(Settings.SwallowTime + Dt + 1e-3f));
            Assert.That(fragment.Scale, Is.LessThan(0.55f));
        }

        [Test]
        public void Step_WallBetweenFragmentAndHole_StopsTheFragment()
        {
            _walls.Dispose();
            _walls = new NativeArray<WallSegment>(
                new[] { new WallSegment(new float2(1.7f, 0f), new float2(0.3f, 20f), 0f) }, Allocator.Persistent);
            Fragment fragment = Pulled(new float2(3.5f, 0f), new float2(-16f, 0f));

            for (int i = 0; i < 300; i++)
            {
                Step(ref fragment, Hole(0f));
                Assert.That(fragment.Position.x, Is.GreaterThan(1.7f), $"step {i}");
            }

            Assert.That(fragment.State, Is.EqualTo(FragmentState.Pulled));
        }

        [Test]
        public void Step_BelowTheLimit_IsLost()
        {
            Fragment fragment = Pulled(new float2(0f, -30f), float2.zero);
            Step(ref fragment, Hole(0f));
            Assert.That(fragment.State, Is.EqualTo(FragmentState.Lost));
        }

        private static HoleField Hole(float2 center) =>
            new() { Center = center, FieldRadius = 4f, DiscRadius = 1.2f, Strength = 1f, Ceiling = 100f };

        private static Fragment Pulled(float2 position, float2 velocity) => new()
        {
            State = FragmentState.Pulled,
            Position = position,
            Velocity = velocity,
            Size = 0.26f,
            Scale = 1f,
            Variation = 0.5f,
        };

        private static Fragment Attached(float2 local) => new()
        {
            State = FragmentState.Attached,
            LocalPosition = local,
            Size = 0.26f,
            Scale = 1f,
            Variation = 0.5f,
        };

        private void Step(ref Fragment fragment, HoleField hole, BodyPose body = default) =>
            FragmentMotion.Step(ref fragment, body, hole, Settings, _walls.AsReadOnly(), -20f, Dt);
    }
}
