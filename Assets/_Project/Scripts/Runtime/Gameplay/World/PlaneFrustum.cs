using _Project.Simulation;
using Unity.Mathematics;
using UnityEngine;

namespace _Project.World
{
    /// <summary>
    /// Perspective of an eye that looks straight ahead from above the picture. The plane z = 0 stays an exact
    /// rectangle, so the borders of the screen mean the same for the rules as in a flat game, while everything behind
    /// the plane shows its upper side.
    /// </summary>
    public readonly struct PlaneFrustum
    {
        public readonly float EyeHeight;
        public readonly float EyeDistance;

        /// <param name="eyeHeight">Over the centre of the picture.</param>
        /// <param name="eyeDistance">To the plane z = 0.</param>
        public PlaneFrustum(float eyeHeight, float eyeDistance)
        {
            EyeHeight = eyeHeight;
            EyeDistance = eyeDistance;
        }

        /// <param name="halfSize">Part of the plane z = 0 that fills the screen.</param>
        public Matrix4x4 Projection(Vector2 halfSize, float near, float far)
        {
            float scale = near / EyeDistance;
            return Matrix4x4.Frustum(
                -halfSize.x * scale,
                halfSize.x * scale,
                (-halfSize.y - EyeHeight) * scale,
                (halfSize.y - EyeHeight) * scale,
                near,
                far);
        }

        /// <summary>How far a point moves for the eye per unit of depth, if it must stay at its place on the screen.</summary>
        public float2 LookSlope(float2 point, float2 center) =>
            (point - center - new float2(0f, EyeHeight)) / EyeDistance;

        /// <summary>What the screen shows at a depth behind the plane z = 0.</summary>
        public ViewBounds At(in ViewBounds view, float depth)
        {
            float2 center = view.Center - new float2(0f, EyeHeight) * (depth / EyeDistance);
            return new ViewBounds(center, view.HalfSize * (1f + depth / EyeDistance));
        }
    }
}
