using _Project.Simulation;
using _Project.World;
using NUnit.Framework;
using Unity.Mathematics;
using UnityEngine;

namespace _Project.Tests
{
    public sealed class PlaneFrustumTests
    {
        private static readonly PlaneFrustum Frustum = new(9f, 16f);

        [TestCase(9f, 16f)]
        [TestCase(9f, 20f)]
        [TestCase(2f, 3f)]
        [TestCase(3f, 4f)]
        public void Projection_PlaneOfTheRules_FillsTheScreenExactly(float width, float height)
        {
            var half = new Vector2(5f, 5f * height / width);
            Matrix4x4 projection = Frustum.Projection(half, 10f, 70f);

            foreach (Vector2 corner in new Vector2[] { new(-1f, -1f), new(1f, -1f), new(1f, 1f), new(-1f, 1f), Vector2.zero })
            {
                Vector2 point = Vector2.Scale(corner, half);
                Assert.That(Vector2.Distance(OnScreen(projection, point, 0f), corner), Is.LessThan(1e-4f));
            }
        }

        [Test]
        public void Projection_BehindThePlane_ShowsTheUpperSide()
        {
            Matrix4x4 projection = Frustum.Projection(new Vector2(5f, 8.9f), 10f, 70f);
            float front = OnScreen(projection, new Vector2(0f, 8f), 0f).y;
            float back = OnScreen(projection, new Vector2(0f, 8f), MatterVolume.Depth).y;
            Assert.That(back, Is.GreaterThan(front), "even at the top of the screen");
        }

        [Test]
        public void LookSlope_PointMovedAlongIt_StaysOnTheScreen()
        {
            Matrix4x4 projection = Frustum.Projection(new Vector2(5f, 8.9f), 10f, 70f);
            var point = new float2(3f, -4f);
            float2 moved = point + Frustum.LookSlope(point, float2.zero) * 2f;
            float gap = Vector2.Distance(OnScreen(projection, point, 0f), OnScreen(projection, moved, 2f));
            Assert.That(gap, Is.LessThan(1e-4f));
        }

        [Test]
        public void At_Depth_IsWhatTheScreenShowsThere()
        {
            Matrix4x4 projection = Frustum.Projection(new Vector2(5f, 8.9f), 10f, 70f);
            ViewBounds far = Frustum.At(new ViewBounds(float2.zero, new float2(5f, 8.9f)), 20f);
            Vector2 corner = OnScreen(projection, far.Center + far.HalfSize, 20f);
            Assert.That(Vector2.Distance(corner, Vector2.one), Is.LessThan(1e-4f));
        }

        private static Vector2 OnScreen(Matrix4x4 projection, Vector2 point, float depth)
        {
            // The camera looks along -z in its own space.
            var local = new Vector3(point.x, point.y - Frustum.EyeHeight, -(Frustum.EyeDistance + depth));
            return projection.MultiplyPoint(local);
        }
    }
}
