using Unity.Mathematics;

namespace _Project.Simulation
{
    /// <summary>
    /// Moves the hole after the finger. The hole rides with the camera and nothing in the world stops it: dark walls
    /// are an obstacle for the fragments only.
    /// </summary>
    public sealed class HoleMotor
    {
        private const float BottomMargin = 0.6f;

        // Leaves a strip where the player sees what comes before the disc reaches it.
        private const float TopMargin = 2.5f;

        private readonly HoleSettings _settings;
        private float2 _target;

        public HoleMotor(HoleSettings settings) => _settings = settings;

        public float2 Position { get; private set; }

        public float2 Velocity { get; private set; }

        public void Place(float2 position)
        {
            Position = position;
            _target = position;
            Velocity = float2.zero;
        }

        /// <summary>Shifts the point the hole wants to be at.</summary>
        public void Steer(float2 delta) => _target += delta;

        public void Step(in ViewBounds view, float cameraRise, float dt)
        {
            var rise = new float2(0f, cameraRise);
            _target = Limit(_target + rise, view);

            float follow = 1f - math.exp(-dt / _settings.FollowTime);
            float2 way = rise + (_target - rise - Position) * follow;
            Velocity = way / dt;
            Position += way;
        }

        private static float2 Limit(float2 target, in ViewBounds view)
        {
            float2 lowest = view.Center - view.HalfSize + new float2(0f, BottomMargin);
            float2 highest = view.Center + view.HalfSize - new float2(0f, TopMargin);
            return math.clamp(target, lowest, highest);
        }
    }
}
