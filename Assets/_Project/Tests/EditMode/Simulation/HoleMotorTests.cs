using System;
using _Project.Simulation;
using NUnit.Framework;
using Unity.Mathematics;

namespace _Project.Tests
{
    public sealed class HoleMotorTests
    {
        private const float Dt = 1f / 60f;
        private const float Rise = 2.27f * Dt;

        private WallField _walls;
        private HoleMotor _motor;
        private float _cameraY;

        [SetUp]
        public void SetUp()
        {
            _walls = new WallField();
            _motor = new HoleMotor(HoleSettings.Default);
            _motor.Place(float2.zero);
            _cameraY = 0f;
        }

        [TearDown]
        public void TearDown() => _walls.Dispose();

        [Test]
        public void Step_NoInput_KeepsItsPlaceOnTheScreen()
        {
            Run(2f);
            Assert.That(_motor.Position.y, Is.EqualTo(_cameraY).Within(1e-3f));
        }

        [Test]
        public void Step_Steered_ArrivesWithoutJump()
        {
            _motor.Steer(new float2(3f, 0f));
            Run(Dt);
            Assert.That(_motor.Position.x, Is.InRange(0.1f, 2f));
            Run(0.5f);
            Assert.That(_motor.Position.x, Is.EqualTo(3f).Within(0.01f));
        }

        [Test]
        public void Step_SteeredFarOut_StaysOnTheField()
        {
            _motor.Steer(new float2(100f, 100f));
            Run(1f);
            Assert.That(_motor.Position.x, Is.EqualTo(5f).Within(0.01f));
            Assert.That(_motor.Position.y - _cameraY, Is.EqualTo(7.5f).Within(0.05f));
        }

        [Test]
        public void Step_WallInTheWay_HoleStaysOnItsSide()
        {
            _walls.Add(0, new WallSegment(new float2(2f, 0f), new float2(0.33f, 100f), 0f));
            _motor.Steer(new float2(4.5f, 0f));
            Run(1f);
            Assert.That(_motor.Position.x, Is.LessThan(2f - 0.165f - 1f + 0.01f));
            Assert.That(_motor.Contact.x, Is.LessThan(0f));
        }

        [Test]
        public void Step_WallAboveHoldsTheHole_CameraLeavesItBelow()
        {
            _walls.Add(0, new WallSegment(new float2(0f, 1.5f), new float2(20f, 0.4f), 0f));
            Run(2f);
            Assert.That(_motor.IsBelow(View()), Is.False);
            Run(3f);
            Assert.That(_motor.IsBelow(View()), Is.True);
        }

        [Test]
        public void Step_WallIsGone_HoleDoesNotFlyOffAfterTheFinger()
        {
            _walls.Add(0, new WallSegment(new float2(1.5f, 0f), new float2(0.33f, 100f), 0f));
            _motor.Steer(new float2(5f, 0f));
            Run(1f);
            float stuckAt = _motor.Position.x;
            _walls.Clear();
            Run(1f);
            Assert.That(_motor.Position.x - stuckAt, Is.LessThanOrEqualTo(HoleSettings.Default.Leash + 0.01f));
        }

        [Test]
        public void ImpactSpeed_HittingAWall_IsReported()
        {
            _walls.Add(0, new WallSegment(new float2(1.3f, 0f), new float2(0.4f, 100f), 0f));
            _motor.Steer(new float2(4f, 0f));
            Run(Dt);
            Assert.That(_motor.ImpactSpeed, Is.GreaterThan(5f));
        }

        private ViewBounds View() => new(new float2(0f, _cameraY), new float2(5f, 7.5f));

        private void Run(float seconds)
        {
            for (int i = 0; i < Math.Round(seconds / Dt); i++)
            {
                _cameraY += Rise;
                _motor.Step(View(), Rise, _walls.Walls, Dt);
            }
        }
    }
}
