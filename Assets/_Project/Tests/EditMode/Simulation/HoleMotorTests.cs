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

        private HoleMotor _motor;
        private float _cameraY;

        [SetUp]
        public void SetUp()
        {
            _motor = new HoleMotor(HoleSettings.Default);
            _motor.Place(float2.zero);
            _cameraY = 0f;
        }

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
            Assert.That(_motor.Position.y - _cameraY, Is.EqualTo(5f).Within(0.05f));
        }

        private ViewBounds View() => new(new float2(0f, _cameraY), new float2(5f, 7.5f));

        private void Run(float seconds)
        {
            for (int i = 0; i < Math.Round(seconds / Dt); i++)
            {
                _cameraY += Rise;
                _motor.Step(View(), Rise, Dt);
            }
        }
    }
}
