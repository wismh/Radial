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
        [SerializeField] private float distance = 10f;

        private Camera _camera;
        private float _height;

        public float HalfHeight { get; private set; }

        /// <summary>Playable part of the view, without shake.</summary>
        public ViewBounds View => new(new float2(0f, _height), new float2(PlayField.HalfWidth, HalfHeight));

        /// <summary>World units per screen pixel.</summary>
        public float UnitsPerPixel => 2f * HalfHeight / Screen.height;

        public Transform Transform => _camera.transform;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            Fit();
        }

        public void MoveTo(float height) => _height = height;

        /// <summary>Applies the picture of this frame.</summary>
        /// <param name="zoom">1 is normal, above is closer.</param>
        public void Render(Vector2 shake, float shakeDegrees, float zoom)
        {
            Fit();
            _camera.orthographicSize = HalfHeight / zoom;
            _camera.transform.SetPositionAndRotation(
                new Vector3(shake.x, _height + shake.y, -distance), Quaternion.Euler(0f, 0f, shakeDegrees));
        }

        private void Fit() => HalfHeight = Mathf.Max(PlayField.HalfWidth / _camera.aspect, minHeight * 0.5f);
    }
}
