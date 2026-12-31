using _Project.Simulation;
using _Project.World;
using Unity.Mathematics;
using UnityEngine;

namespace _Project.Hole
{
    /// <summary>
    /// The hole as a game object: the motor plus a field that opens over the whole screen at the finish.
    /// </summary>
    public sealed class HoleController
    {
        private const float FeastRadius = 16f;
        private const float FeastTime = 0.35f;

        private readonly HoleSettings _settings;
        private readonly HoleMotor _motor;

        private float _fieldRadius;
        private float _targetRadius;

        public HoleController(HoleSettings settings)
        {
            _settings = settings;
            _motor = new HoleMotor(settings);
            Place(float2.zero);
        }

        public float2 Position => _motor.Position;

        public float2 Velocity => _motor.Velocity;

        public float DiscRadius => _settings.DiscRadius;

        public float FieldRadius => _fieldRadius;

        public void Place(float2 position)
        {
            _motor.Place(position);
            _fieldRadius = _targetRadius = _settings.FieldRadius;
        }

        public void Steer(Vector2 delta) => _motor.Steer(delta);

        /// <summary>Swallows everything on the screen.</summary>
        public void Feast() => _targetRadius = FeastRadius;

        public void Step(in ViewBounds view, float cameraRise, float dt)
        {
            _motor.Step(view, cameraRise, dt);
            _fieldRadius = Feel.Smoothing.Towards(_fieldRadius, _targetRadius, dt, FeastTime);
        }

        public HoleField FieldIn(in ViewBounds view) => new()
        {
            Center = _motor.Position,
            FieldRadius = _fieldRadius,
            DiscRadius = _settings.DiscRadius,
            Ceiling = view.Top,
        };
    }
}
