using _Project.Levels;
using NUnit.Framework;

namespace _Project.Tests
{
    public sealed class MotionCurveTests
    {
        [Test]
        public void Evaluate_TimeZero_NeverMovesTheBody([Values] MotionType type)
        {
            MotionOffset offset = MotionCurve.Evaluate(new MotionDefinition(type, 3f, 2f), 0f);
            Assert.That(new[] { offset.X, offset.Y, offset.Degrees }, Is.All.EqualTo(0f));
        }

        [Test]
        public void Evaluate_QuarterPeriod_ReachesAmplitude()
        {
            Assert.That(Evaluate(MotionType.SlideX, 0.5f).X, Is.EqualTo(3f).Within(1e-3f));
            Assert.That(Evaluate(MotionType.SlideY, 0.5f).Y, Is.EqualTo(3f).Within(1e-3f));
            Assert.That(Evaluate(MotionType.Pendulum, 0.5f).Degrees, Is.EqualTo(3f).Within(1e-3f));
            Assert.That(Evaluate(MotionType.Rotate, 0.5f).Degrees, Is.EqualTo(90f).Within(1e-3f));
        }

        [TestCase(ActivationType.OnEnterScreen, 0f, 99f, false, true)]
        [TestCase(ActivationType.Delay, 0.9f, 99f, false, false)]
        [TestCase(ActivationType.Delay, 1f, 99f, false, true)]
        [TestCase(ActivationType.DistanceToBalloon, 9f, 1.1f, false, false)]
        [TestCase(ActivationType.DistanceToBalloon, 0f, 1f, false, true)]
        [TestCase(ActivationType.OnTouched, 9f, 0f, false, false)]
        [TestCase(ActivationType.OnTouched, 0f, 99f, true, true)]
        public void IsMet_DependsOnlyOnItsOwnCondition(
            ActivationType type, float seconds, float distance, bool touched, bool expected)
        {
            Assert.That(new ActivationDefinition(type, 1f).IsMet(seconds, distance, touched), Is.EqualTo(expected));
        }

        private static MotionOffset Evaluate(MotionType type, float time) =>
            MotionCurve.Evaluate(new MotionDefinition(type, 3f, 2f), time);
    }
}
