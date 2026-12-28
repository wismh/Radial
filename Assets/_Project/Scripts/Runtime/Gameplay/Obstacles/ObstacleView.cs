using System.Collections.Generic;
using _Project.Content;
using _Project.Levels;
using _Project.Simulation;
using UnityEngine;
using Zenject;

namespace _Project.Obstacles
{
    /// <summary>
    /// Body of a white obstacle. Shows the whole mesh until the first bite; after that its fragments are drawn by the
    /// fragment renderer from exactly the same places, so the switch is invisible.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(CustomCollider2D), typeof(MeshFilter))]
    public sealed class ObstacleView : MonoBehaviour
    {
        private const float Density = 1f;

        private Rigidbody2D _body;
        private CustomCollider2D _collider;
        private MeshFilter _filter;
        private MeshRenderer _renderer;
        private PhysicsShapeGroup2D _shapes;
        private readonly List<Vector2> _corners = new();

        public Rigidbody2D Body => _body;

        public BodyPose Pose => new()
        {
            Position = _body.position,
            Rotation = _body.rotation * Mathf.Deg2Rad,
            Velocity = _body.linearVelocity,
            AngularVelocity = _body.angularVelocity * Mathf.Deg2Rad,
        };

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _collider = GetComponent<CustomCollider2D>();
            _filter = GetComponent<MeshFilter>();
            _renderer = GetComponent<MeshRenderer>();
            _shapes = new PhysicsShapeGroup2D();
        }

        public void Show(SlicedShape shape, Vector2 position, float degrees)
        {
            transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 0f, degrees));
            _filter.sharedMesh = shape.Whole;
            _renderer.enabled = true;

            _body.simulated = true;
            _body.bodyType = RigidbodyType2D.Kinematic;
            _body.position = position;
            _body.rotation = degrees;
            _body.linearVelocity = Vector2.zero;
            _body.angularVelocity = 0f;
            SetWholeCollider(shape);
        }

        /// <summary>Lets the body fall and be pushed.</summary>
        public void Release(float gravity)
        {
            _body.bodyType = RigidbodyType2D.Dynamic;
            _body.gravityScale = gravity;
            _body.WakeUp();
        }

        public void HideWhole() => _renderer.enabled = false;

        /// <summary>Nothing is attached any more: no collider, no motion.</summary>
        public void Dissolve() => _body.simulated = false;

        /// <summary>Replaces the collider with rectangles that cover the cells that are left.</summary>
        public void SetBittenCollider(SlicedShape shape, List<RectInt> rects, int fragmentsLeft)
        {
            _shapes.Clear();

            foreach (RectInt rect in rects)
            {
                Vector2 size = Vector2.Scale(rect.size, shape.CellSize);
                _shapes.AddBox(shape.Origin + Vector2.Scale(rect.center, shape.CellSize), size);
            }

            Apply(shape.Area * fragmentsLeft / shape.Fragments.Count);
        }

        private void SetWholeCollider(SlicedShape shape)
        {
            _shapes.Clear();

            if (shape.CircleRadius > 0f)
            {
                _shapes.AddCircle(Vector2.zero, shape.CircleRadius);
            }
            else
            {
                foreach (ColliderPart part in shape.ColliderParts)
                {
                    _corners.Clear();
                    _corners.AddRange(part.Points);
                    _shapes.AddPolygon(_corners);
                }
            }

            Apply(shape.Area);
        }

        private void Apply(float area)
        {
            _collider.SetCustomShapes(_shapes);
            _body.mass = Mathf.Max(0.05f, area * Density);
        }

        public sealed class Pool : MonoMemoryPool<ObstacleView>
        {
        }
    }
}
