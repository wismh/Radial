using System.Collections.Generic;
using System.Linq;
using _Project.Feel;
using NUnit.Framework;

namespace _Project.Tests
{
    public sealed class HapticSchedulerTests
    {
        private const float Frame = 0.01f;

        private Recorder _device;
        private HapticScheduler _scheduler;

        [SetUp]
        public void SetUp()
        {
            _device = new Recorder();
            _scheduler = new HapticScheduler(_device);
        }

        [Test]
        public void Tick_AnyMixOfSignals_KeepsMinimumSpacing()
        {
            Run(3f, 1f, _ => _scheduler.Request(HapticKind.Light));
            Assert.That(_device.Spacings(), Is.All.GreaterThanOrEqualTo(HapticScheduler.MinSpacing - 1e-3f));
        }

        [Test]
        public void Tick_NoIntake_IsSilent()
        {
            Run(1f, 0f);
            Assert.That(_device.Pulses, Is.Empty);
        }

        [Test]
        public void Tick_StrongerIntake_TicksFasterAndHarder()
        {
            Run(1f, 0.1f);
            int weakCount = _device.Pulses.Count;
            float weakStrength = _device.Pulses[0].Strength;
            _device.Pulses.Clear();
            Run(1f, 1f);

            Assert.That(_device.Pulses.Count, Is.GreaterThan(weakCount * 1.5f));
            Assert.That(_device.Pulses[0].Strength, Is.GreaterThan(weakStrength));
        }

        [Test]
        public void Request_SeveralAtOnce_StrongestWins()
        {
            _scheduler.Request(HapticKind.Light);
            _scheduler.Request(HapticKind.Error);
            _scheduler.Request(HapticKind.Medium);
            Run(0.2f, 0f);
            Assert.That(_device.Pulses.Select(pulse => pulse.Kind), Is.EqualTo(new[] { HapticKind.Error }));
        }

        [Test]
        public void Request_Accent_MutesTicksForAWhile()
        {
            Run(0.5f, 1f);
            _device.Pulses.Clear();
            _scheduler.Request(HapticKind.Medium);
            Run(0.5f, 1f);

            Assert.That(_device.Pulses[0].Kind, Is.EqualTo(HapticKind.Medium));
            Assert.That(_device.Spacings()[0], Is.GreaterThanOrEqualTo(HapticScheduler.SilenceAfterAccent - 1e-3f));
        }

        [Test]
        public void Enabled_SwitchedOff_NothingReachesTheDevice()
        {
            _scheduler.Enabled = false;
            _scheduler.Request(HapticKind.Error);
            Run(1f, 1f);
            Assert.That(_device.Pulses, Is.Empty);
        }

        private void Run(float seconds, float intake, System.Action<int> beforeFrame = null)
        {
            for (int i = 0; i < seconds / Frame; i++)
            {
                beforeFrame?.Invoke(i);
                _device.Time += Frame;
                _scheduler.Tick(Frame, intake);
            }
        }

        private sealed class Recorder : IHapticDevice
        {
            public readonly List<(HapticKind Kind, float Time, float Strength)> Pulses = new();

            public float Time;

            public void Vibrate(HapticKind kind, int milliseconds, float strength) =>
                Pulses.Add((kind, Time, strength));

            public float[] Spacings() =>
                Pulses.Zip(Pulses.Skip(1), (a, b) => b.Time - a.Time).ToArray();
        }
    }
}
