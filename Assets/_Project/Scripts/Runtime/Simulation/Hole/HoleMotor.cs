using Unity.Collections;
using Unity.Mathematics;

namespace _Project.Simulation
{
    /// <summary>
    /// Moves the hole after the finger. The hole rides with the camera, walls stand still in the world, so a wall
    /// "pushes" the hole down the screen without any code for it.
    /// </summary>
    public sealed class HoleMotor
    {
        // The player cannot steer into the bottom edge: only a wall may drag the hole out of the screen.
        private const float BottomMargin = 0.6f;

        // Leaves a strip where the player sees what comes before the disc reaches it.
        private const float TopMargin = 2.5f;

        private readonly HoleSettings _settings;
        private float2 _target;

        public HoleMotor(HoleSettings settings) => _settings = settings;

        public float2 Position { get; private set; }

        public float2 Velocity { get; private set; }

        /// <summary>Sum of normals of the walls touched in the last step; zero when free.</summary>
        public float2 Contact { get; private set; }

        /// <summary>Speed lost against a wall in the last step.</summary>
        public float ImpactSpeed { get; private set; }

        public void Place(float2 position)
        {
            Position = position;
            _target = position;
            Velocity = float2.zero;
            Contact = float2.zero;
            ImpactSpeed = 0f;
        }

        /// <summary>Shifts the point the hole wants to be at.</summary>
        public void Steer(float2 delta) => _target += delta;

        public void Step(in ViewBounds view, float cameraRise, NativeArray<WallSegment>.ReadOnly walls, float dt)
        {
            var rise = new float2(0f, cameraRise);
            _target = Limit(_target + rise, view);

            float follow = 1f - math.exp(-dt / _settings.FollowTime);
            float2 wanted = rise + (_target - rise - Position) * follow;
            float2 position = Position;
            Contact = WallGeometry.Move(ref position, wanted, _settings.BodyRadius, walls);

            Velocity = (position - Position) / dt;
            ImpactSpeed = math.max(0f, math.length(wanted) / dt - math.length(Velocity));
            Position = position;
        }

        /// <summary>True when nothing of the disc is left on the screen.</summary>
        public bool IsBelow(in ViewBounds view) => DistanceToExit(view) <= 0f;

        /// <summary>How much of the way down the hole still has before it leaves the screen.</summary>
        public float DistanceToExit(in ViewBounds view) => Position.y + _settings.DiscRadius - view.Bottom;

        private float2 Limit(float2 target, in ViewBounds view)
        {
            float2 lead = target - Position;
            float distance = math.length(lead);

            // A finger far behind a wall must not make the hole fly off once the wall is gone.
            if (distance > _settings.Leash && math.lengthsq(Contact) > 0f)
            {
                target = Position + lead * (_settings.Leash / distance);
            }

            float2 lowest = view.Center - view.HalfSize + new float2(0f, BottomMargin);
            float2 highest = view.Center + view.HalfSize - new float2(0f, TopMargin);
            return math.clamp(target, lowest, highest);
        }
    }
}
