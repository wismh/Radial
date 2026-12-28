using _Project.Simulation;
using _Project.World;
using Unity.Mathematics;
using UnityEngine;

namespace _Project.Hole
{
    /// <summary>
    /// The hole as a game object: the motor plus what the run does to it. It opens over the whole screen at the finish
    /// and closes when it is lost.
    /// </summary>
    public sealed class HoleController
    {
        private const float FeastRadius = 16f;
        private const float FeastTime = 0.35f;
        private const float CollapseTime = 0.12f;

        private readonly HoleSettings _settings;
        private readonly HoleMotor _motor;

        private float _fieldRadius;
        private float _targetRadius;
        private float _size;
        private float _targetSize;

        public HoleController(HoleSettings settings)
        {
            _settings = settings;
            _motor = new HoleMotor(settings);
            Place(float2.zero);
        }

        public float2 Position => _motor.Position;

        public float2 Velocity => _motor.Velocity;

        public float2 Contact => _motor.Contact;

        public float ImpactSpeed => _motor.ImpactSpeed;

        public float DiscRadius => _settings.DiscRadius;

        public float FieldRadius => _fieldRadius;

        /// <summary>1 normally, goes to 0 when the hole collapses.</summary>
        public float Size => _size;

        public void Place(float2 position)
        {
            _motor.Place(position);
            _fieldRadius = _targetRadius = _settings.FieldRadius;
            _size = _targetSize = 1f;
        }

        public void Steer(Vector2 delta) => _motor.Steer(delta);

        /// <summary>Swallows everything on the screen.</summary>
        public void Feast() => _targetRadius = FeastRadius;

        public void Collapse() => _targetSize = 0f;

        public void Step(in ViewBounds view, float cameraRise, WallField walls, float dt)
        {
            _motor.Step(view, cameraRise, walls.Walls, dt);
            _fieldRadius = Feel.Smoothing.Towards(_fieldRadius, _targetRadius, dt, FeastTime);
            _size = Feel.Smoothing.Towards(_size, _targetSize, dt, CollapseTime);
        }

        public HoleField FieldIn(in ViewBounds view) => new()
        {
            Center = _motor.Position,
            FieldRadius = _fieldRadius,
            DiscRadius = _settings.DiscRadius,
            Strength = _targetSize > 0f ? 1f : 0f,
            Ceiling = view.Top,
        };

        public bool IsBelow(in ViewBounds view) => _motor.IsBelow(view);

        public float DistanceToExit(in ViewBounds view) => _motor.DistanceToExit(view);
    }
}
