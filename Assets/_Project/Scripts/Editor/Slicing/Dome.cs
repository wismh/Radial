using UnityEngine;

namespace _Project.Editor.Slicing
{
    /// <summary>
    /// Makes a ball of a disc: the front swells towards the player, the back is narrower. The rim stays in the plane of
    /// the rules.
    /// </summary>
    public readonly struct Dome
    {
        private const float BackShare = 0.62f;

        private readonly Vector2 _center;
        private readonly float _radius;
        private readonly float _height;

        public Dome(Vector2 center, float radius, float height)
        {
            _center = center;
            _radius = radius;
            _height = height;
        }

        public static Dome Flat => new(Vector2.zero, 1f, 0f);

        public bool IsFlat => _height <= 0f;

        public float BulgeAt(Vector2 point) =>
            _height * Mathf.Max(0f, 1f - (point - _center).sqrMagnitude / (_radius * _radius));

        /// <summary>Place of a point on the back side.</summary>
        public Vector2 ToBack(Vector2 point) => IsFlat ? point : _center + (point - _center) * BackShare;

        /// <summary>The wall of a ball turns away from the player.</summary>
        public Vector3 TiltWall(Vector2 normal, float depth) => IsFlat
            ? normal
            : new Vector3(normal.x, normal.y, _radius * (1f - BackShare) / depth).normalized;

        public Vector3 NormalAt(Vector2 point)
        {
            Vector2 slope = (point - _center) * (2f * _height / (_radius * _radius));
            return new Vector3(slope.x, slope.y, -1f).normalized;
        }
    }
}
