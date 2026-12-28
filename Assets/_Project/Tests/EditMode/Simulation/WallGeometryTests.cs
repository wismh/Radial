using System;
using _Project.Simulation;
using NUnit.Framework;
using Unity.Collections;
using Unity.Mathematics;

namespace _Project.Tests
{
    public sealed class WallGeometryTests
    {
        private static readonly WallSegment Upright = new(float2.zero, new float2(0.4f, 10f), 0f);

        [Test]
        public void Resolve_FarAway_DoesNothing()
        {
            var position = new float2(3f, 0f);
            Assert.That(WallGeometry.Resolve(ref position, 1f, Upright, out _), Is.False);
            Assert.That(position.x, Is.EqualTo(3f));
        }

        [Test]
        public void Resolve_Overlapping_PushesToTheSurface()
        {
            var position = new float2(0.7f, 1f);
            Assert.That(WallGeometry.Resolve(ref position, 1f, Upright, out float2 normal), Is.True);
            Assert.That(position.x, Is.EqualTo(1.2f).Within(1e-4f));
            Assert.That(position.y, Is.EqualTo(1f).Within(1e-4f));
            Assert.That(normal.x, Is.EqualTo(1f).Within(1e-4f));
        }

        [Test]
        public void Resolve_CentreInsideWall_LeavesThroughNearestSide()
        {
            var position = new float2(-0.05f, 0f);
            WallGeometry.Resolve(ref position, 0.5f, Upright, out _);
            Assert.That(position.x, Is.EqualTo(-0.7f).Within(1e-4f));
        }

        [Test]
        public void Resolve_Corner_PushesDiagonally()
        {
            var position = new float2(0.4f, 5.2f);
            WallGeometry.Resolve(ref position, 0.5f, Upright, out float2 normal);
            Assert.That(normal.x, Is.EqualTo(normal.y).Within(1e-3f));
            Assert.That(math.distance(position, new float2(0.2f, 5f)), Is.EqualTo(0.5f).Within(1e-4f));
        }

        [Test]
        public void Resolve_RotatedWall_PushesAlongItsNormal()
        {
            var wall = new WallSegment(float2.zero, new float2(10f, 0.4f), math.radians(30f));
            var position = new float2(0f, 0.5f);
            WallGeometry.Resolve(ref position, 1f, wall, out float2 normal);
            Assert.That(math.degrees(math.atan2(normal.y, normal.x)), Is.EqualTo(120f).Within(0.01f));
        }

        [TestCase(0.3f)]
        [TestCase(3f)]
        [TestCase(40f)]
        public void Move_StraightIntoWall_NeverJumpsOver(float distance)
        {
            using var walls = new NativeArray<WallSegment>(new[] { Upright }, Allocator.Temp);
            var position = new float2(-1.5f, 0f);
            float2 contact = WallGeometry.Move(ref position, new float2(distance, 0f), 1f, walls.AsReadOnly());
            Assert.That(position.x, Is.LessThanOrEqualTo(-1.2f + 1e-3f));
            Assert.That(contact.x < 0f, Is.EqualTo(distance > 0.3f));
        }

        [Test]
        public void Move_AtAnAngle_SlidesAlongTheWall()
        {
            using var walls = new NativeArray<WallSegment>(new[] { Upright }, Allocator.Temp);
            var position = new float2(-1.3f, 0f);
            WallGeometry.Move(ref position, new float2(2f, 2f), 1f, walls.AsReadOnly());
            Assert.That(position.x, Is.EqualTo(-1.2f).Within(1e-3f));
            Assert.That(position.y, Is.EqualTo(2f).Within(1e-2f));
        }

        [Test]
        public void Move_RandomSwipes_NeverCrossesTheWall()
        {
            using var walls = new NativeArray<WallSegment>(
                new[] { new WallSegment(float2.zero, new float2(100000f, 0.3f), 0f) }, Allocator.Temp);
            var random = new Unity.Mathematics.Random(42);
            var position = new float2(0f, 3f);

            for (int i = 0; i < 2000; i++)
            {
                float2 delta = random.NextFloat2(new float2(-3f, -6f), new float2(3f, 5f));
                WallGeometry.Move(ref position, delta, 0.13f, walls.AsReadOnly());
                Assert.That(position.y, Is.GreaterThan(0.27f), $"step {i}");
            }
        }
    }
}
