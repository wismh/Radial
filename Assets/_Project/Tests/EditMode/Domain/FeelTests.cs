using System.Collections.Generic;
using System.Linq;
using _Project.Feel;
using NUnit.Framework;

namespace _Project.Tests
{
    public sealed class FeelTests
    {
        [Test]
        public void IntakeMeter_FullStream_RisesToOneAndNeverAbove()
        {
            var meter = new IntakeMeter();

            for (int i = 0; i < 120; i++)
            {
                meter.Tick(1f / 60f, 20);
                Assert.That(meter.Value, Is.InRange(0f, 1f));
            }

            Assert.That(meter.Value, Is.GreaterThan(0.95f));
        }

        [Test]
        public void IntakeMeter_StreamStops_FallsSlowerThanItRose()
        {
            var meter = new IntakeMeter();
            Run(meter, 60, 0.25f, 150);
            float afterRise = meter.Value;
            Run(meter, 60, 2f, 150);
            float top = meter.Value;
            Run(meter, 60, 0.25f, 0);

            Assert.That(afterRise, Is.GreaterThan(top * 0.6f));
            Assert.That(meter.Value, Is.GreaterThan(top * 0.4f));
            Run(meter, 60, 3f, 0);
            Assert.That(meter.Value, Is.LessThan(0.01f));
        }

        [Test]
        public void IntakeMeter_ThirtyAndSixtyFrames_Agree()
        {
            var slow = new IntakeMeter();
            var fast = new IntakeMeter();
            Run(slow, 30, 0.5f, 120);
            Run(fast, 60, 0.5f, 120);
            Assert.That(slow.Value, Is.EqualTo(fast.Value).Within(0.05f));
        }

        [Test]
        public void ShakeTrauma_ManyHits_IsCappedAndDrains()
        {
            var trauma = new ShakeTrauma();
            trauma.Add(0.9f);
            trauma.Add(0.9f);
            Assert.That(trauma.Strength, Is.EqualTo(1f));
            trauma.Tick(0.5f);
            Assert.That(trauma.Value, Is.EqualTo(0.2f).Within(1e-4f));
            trauma.Tick(5f);
            Assert.That(trauma.Value, Is.Zero);
        }

        [Test]
        public void Ladder_ClearsInARow_ClimbAndPauseResets()
        {
            var ladder = new PentatonicLadder();
            float first = ladder.Next();
            ladder.Tick(0.5f);
            float second = ladder.Next();
            ladder.Tick(PentatonicLadder.ResetAfter);
            float afterPause = ladder.Next();

            Assert.That(first, Is.EqualTo(1f));
            Assert.That(second, Is.GreaterThan(first));
            Assert.That(afterPause, Is.EqualTo(1f));
        }

        [Test]
        public void Cooldown_UsedTwice_WaitsForInterval()
        {
            var cooldown = new Cooldown(0.3f);
            Assert.That(cooldown.TryUse(), Is.True);
            cooldown.Tick(0.2f);
            Assert.That(cooldown.TryUse(), Is.False);
            cooldown.Tick(0.2f);
            Assert.That(cooldown.TryUse(), Is.True);
        }

        private static void Run(IntakeMeter meter, int fps, float seconds, int perSecond)
        {
            for (int i = 0; i < fps * seconds; i++)
            {
                meter.Tick(1f / fps, perSecond / fps);
            }
        }
    }
}
