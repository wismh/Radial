using _Project.Levels;
using _Project.Simulation;
using Unity.Mathematics;
using UnityEngine;

namespace _Project.World
{
    /// <summary>
    /// Climbs together with the balloon. Knows two pictures of the world: the calm one, used by all rules, and the
    /// shaken one that is only drawn.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class GameCamera : MonoBehaviour
    {
        [Tooltip("The view is never lower than this, so on wide screens the field keeps its height.")]
        [SerializeField] private float minHeight = 15f;
        [Header("Eye, in half heights of the view")]
        [Tooltip("Over the centre. Above 1 every body shows its upper side.")]
        [SerializeField] private float eyeHeight = 1.1f;
        [SerializeField] private float eyeDistance = 1.8f;
        [Header("Clip planes, from the plane of the game")]
        [SerializeField] private float nearGap = 4f;
        [SerializeField] private float farGap = 60f;

        private Camera _camera;
        private float _height;

        public float HalfHeight { get; private set; }

        /// <summary>Playable part of the view, without shake.</summary>
        public ViewBounds View => new(new float2(0f, _height), new float2(PlayField.HalfWidth, HalfHeight));

        /// <summary>World units per screen pixel.</summary>
        public float UnitsPerPixel => 2f * HalfHeight / Screen.height;

        public Transform Transform => _camera.transform;

        private PlaneFrustum Frustum => new(HalfHeight * eyeHeight, HalfHeight * eyeDistance);

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            Fit();
        }

        public void MoveTo(float height) => _height = height;

        /// <summary>Whole width of the screen at a depth, side fields of a tablet included.</summary>
        public ViewBounds ScreenAt(float depth) =>
            Frustum.At(new ViewBounds(new float2(0f, _height), new float2(HalfHeight * _camera.aspect, HalfHeight)), depth);

        /// <summary>See <see cref="PlaneFrustum.LookSlope"/>.</summary>
        public float2 LookSlope(float2 point) => Frustum.LookSlope(point, new float2(0f, _height));

        /// <summary>A point in front of the plane that covers the given one on the screen.</summary>
        public Vector3 InFrontOf(float2 point, float gap)
        {
            float2 shifted = point - LookSlope(point) * gap;
            return new Vector3(shifted.x, shifted.y, -gap);
        }

        /// <summary>Applies the picture of this frame.</summary>
        /// <param name="zoom">1 is normal, above is closer.</param>
        public void Render(Vector2 shake, float shakeDegrees, float zoom)
        {
            Fit();
            PlaneFrustum frustum = Frustum;
            float near = frustum.EyeDistance - nearGap;
            float far = frustum.EyeDistance + farGap;
            Vector2 halfSize = new Vector2(HalfHeight * _camera.aspect, HalfHeight) / zoom;
            _camera.nearClipPlane = near;
            _camera.farClipPlane = far;
            _camera.projectionMatrix = frustum.Projection(halfSize, near, far);

            // Turned around the centre of the picture: the eye is far above it and would swing the whole world.
            Quaternion roll = Quaternion.Euler(0f, 0f, shakeDegrees);
            Vector3 center = new(shake.x, _height + shake.y, 0f);
            Vector3 eye = roll * new Vector3(0f, frustum.EyeHeight, -frustum.EyeDistance);
            _camera.transform.SetPositionAndRotation(center + eye, roll);
        }

        private void Fit() => HalfHeight = Mathf.Max(PlayField.HalfWidth / _camera.aspect, minHeight * 0.5f);
    }
}
