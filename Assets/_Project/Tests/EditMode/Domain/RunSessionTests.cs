using System;
using System.Collections.Generic;
using _Project.Run;
using NUnit.Framework;

namespace _Project.Tests
{
    public sealed class RunSessionTests
    {
        private RunSession _session;

        [SetUp]
        public void SetUp()
        {
            _session = new RunSession();
            _session.Prepare(2, 100f);
        }

        [Test]
        public void Prepare_ResetsPreviousAttempt()
        {
            _session.Start();
            _session.Travel(50f);
            _session.Lose(LossReason.BalloonHit);
            _session.Prepare(3, 100f);

            Assert.That(_session.Phase, Is.EqualTo(RunPhase.Ready));
            Assert.That(_session.LossReason, Is.EqualTo(LossReason.None));
            Assert.That(_session.Progress, Is.Zero);
            Assert.That(_session.LevelIndex, Is.EqualTo(3));
        }

        [Test]
        public void Start_Twice_Throws()
        {
            _session.Start();
            Assert.Throws<InvalidOperationException>(() => _session.Start());
        }

        [TestCase(LossReason.BalloonHit)]
        [TestCase(LossReason.HoleLeftScreen)]
        public void Lose_WhilePlaying_KeepsReason(LossReason reason)
        {
            _session.Start();
            _session.Lose(reason);
            Assert.That(_session.Phase, Is.EqualTo(RunPhase.Lost));
            Assert.That(_session.LossReason, Is.EqualTo(reason));
        }

        [Test]
        public void Lose_BeforeStart_IsIgnored()
        {
            _session.Lose(LossReason.BalloonHit);
            Assert.That(_session.Phase, Is.EqualTo(RunPhase.Ready));
        }

        [Test]
        public void Lose_AfterFinish_DoesNotTakeVictoryAway()
        {
            _session.Start();
            _session.Travel(100f);
            _session.Lose(LossReason.BalloonHit);
            Assert.That(_session.Phase, Is.EqualTo(RunPhase.Finished));
            Assert.That(_session.LossReason, Is.EqualTo(LossReason.None));
        }

        [Test]
        public void Travel_HalfWay_GivesHalfProgress()
        {
            _session.Start();
            _session.Travel(50f);
            Assert.That(_session.Progress, Is.EqualTo(0.5f));
            Assert.That(_session.Phase, Is.EqualTo(RunPhase.Playing));
        }

        [Test]
        public void Travel_AfterLoss_DoesNotMoveProgress()
        {
            _session.Start();
            _session.Travel(20f);
            _session.Lose(LossReason.BalloonHit);
            _session.Travel(100f);
            Assert.That(_session.Phase, Is.EqualTo(RunPhase.Lost));
            Assert.That(_session.Progress, Is.EqualTo(0.2f));
        }

        [Test]
        public void PhaseChanged_FullRun_IsRaisedOncePerPhase()
        {
            var phases = new List<RunPhase>();
            _session.PhaseChanged += phases.Add;
            _session.Start();
            _session.Travel(100f);
            _session.Travel(200f);
            Assert.That(phases, Is.EqualTo(new[] { RunPhase.Playing, RunPhase.Finished }));
        }
    }
}
