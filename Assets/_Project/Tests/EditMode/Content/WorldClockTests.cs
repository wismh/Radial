using _Project.World;
using NUnit.Framework;

namespace _Project.Tests
{
    public sealed class WorldClockTests
    {
        [Test]
        public void Advance_HitStop_FreezesOnlyForItsLength()
        {
            var clock = new WorldClock();
            clock.HitStop(0.08f);
            Assert.That(clock.Advance(0.05f), Is.Zero);
            Assert.That(clock.Advance(0.05f), Is.EqualTo(0.02f).Within(1e-5f));
            Assert.That(clock.Advance(0.01f), Is.EqualTo(0.01f));
        }

        [Test]
        public void Advance_LongFrame_IsCut() =>
            Assert.That(new WorldClock().Advance(3f), Is.EqualTo(WorldClock.LongestFrame));

        [Test]
        public void Advance_Paused_StandsStill() =>
            Assert.That(new WorldClock { IsPaused = true }.Advance(0.01f), Is.Zero);
    }
}
