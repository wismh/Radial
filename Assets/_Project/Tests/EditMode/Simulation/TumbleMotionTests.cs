using _Project.Simulation;
using NUnit.Framework;
using Unity.Mathematics;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace _Project.Tests
{
    public sealed class TumbleMotionTests
    {
        private const float Disc = 1.2f;

        [Test]
        public void Step_Attached_LiesInThePlane()
        {
            FragmentTumble tumble = Run(FragmentState.Pulled, FragmentTumble.Still, 0.3f, 60);
            TumbleMotion.Step(ref tumble, At(FragmentState.Attached, 0f), float2.zero, Disc, 1f / 60f);
            Assert.That(tumble.Depth, Is.Zero);
            Assert.That(tumble.Looseness, Is.Zero);
            Assert.That(tumble.Rotation, Is.EqualTo(quaternion.identity));
        }

        [Test]
        public void Step_Pulled_HopsWithinTheLimitAndComesBack([Values(0f, 0.3f, 0.61f, 0.99f)] float variation)
        {
            FragmentTumble tumble = FragmentTumble.Still;
            Fragment fragment = At(FragmentState.Pulled, 3f);
            fragment.Variation = variation;
            float closest = 0f;

            for (int i = 0; i < 180; i++)
            {
                TumbleMotion.Step(ref tumble, fragment, float2.zero, Disc, 1f / 60f);
                closest = math.min(closest, tumble.Depth);
                Assert.That(tumble.Depth, Is.LessThan(1e-3f), "never behind its place");
            }

            Assert.That(closest, Is.InRange(-TumbleMotion.MaxHop - 1e-3f, -TumbleMotion.MaxHop * 0.3f));
            Assert.That(tumble.Depth, Is.EqualTo(0f).Within(1e-3f));
        }

        [Test]
        public void Step_CrossesTheRim_DepthHasNoJump()
        {
            FragmentTumble tumble = Run(FragmentState.Pulled, FragmentTumble.Still, 0.1f, 60);
            float before = tumble.Depth;
            Fragment swallowed = At(FragmentState.Committed, Disc);
            float largest = 0f;

            for (int i = 0; i < 15; i++)
            {
                swallowed.Position.x = Disc * (1f - i / 15f);
                TumbleMotion.Step(ref tumble, swallowed, float2.zero, Disc, 1f / 60f);
                largest = math.max(largest, math.abs(tumble.Depth - before));
                before = tumble.Depth;
            }

            Assert.That(largest, Is.LessThan(0.2f));
            Assert.That(tumble.Depth, Is.GreaterThan(0.3f), "it falls down the funnel");
        }

        [TestCase(FragmentState.Pulled)]
        [TestCase(FragmentState.Committed)]
        public void Step_DifferentFrameRates_GiveTheSameDepth(FragmentState state)
        {
            FragmentTumble slow = Run(state, FragmentTumble.Still, 0.3f, 30);
            FragmentTumble fast = Run(state, FragmentTumble.Still, 0.3f, 120);
            Assert.That(slow.Depth, Is.EqualTo(fast.Depth).Within(1e-3f));
        }

        [Test]
        public void Step_ZeroTime_ChangesNothing()
        {
            FragmentTumble before = Run(FragmentState.Pulled, FragmentTumble.Still, 0.2f, 60);
            FragmentTumble after = before;
            TumbleMotion.Step(ref after, At(FragmentState.Pulled, 3f), float2.zero, Disc, 0f);
            Assert.That(after.Depth, Is.EqualTo(before.Depth).Within(1e-6f));
            Assert.That(math.abs(math.dot(after.Rotation, before.Rotation)), Is.EqualTo(1f).Within(1e-5f));
        }

        [Test]
        public void Step_WholeBuffer_AllocatesNothing()
        {
            using var simulation = new FragmentSimulation(1500, 1);
            using var tumbler = new FragmentTumbler(simulation);
            var seeds = new FragmentSeed[1500];
            simulation.TrySpawn(seeds, 0, default, out _);
            tumbler.Step(float2.zero, Disc, 1f / 60f);
            Assert.That(
                () => tumbler.Step(float2.zero, Disc, 1f / 60f),
                Is.Not.AllocatingGCMemory());
        }

        private static FragmentTumble Run(FragmentState state, FragmentTumble tumble, float seconds, int rate)
        {
            for (int i = 0; i < math.round(seconds * rate); i++)
            {
                TumbleMotion.Step(ref tumble, At(state, state == FragmentState.Pulled ? 3f : 0.4f), float2.zero, Disc, 1f / rate);
            }

            return tumble;
        }

        private static Fragment At(FragmentState state, float x) => new()
        {
            State = state,
            Position = new float2(x, 0f),
            Variation = 0.4f,
            Scale = 1f,
        };
    }
}
