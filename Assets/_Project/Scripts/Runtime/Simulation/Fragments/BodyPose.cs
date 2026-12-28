using Unity.Mathematics;

namespace _Project.Simulation
{
    /// <summary>Where an obstacle is and how it moves.</summary>
    public struct BodyPose
    {
        public float2 Position;
        public float2 Velocity;

        /// <summary>Radians.</summary>
        public float Rotation;

        /// <summary>Radians per second.</summary>
        public float AngularVelocity;

        public readonly float2 TransformPoint(float2 local)
        {
            math.sincos(Rotation, out float sin, out float cos);
            return Position + new float2(local.x * cos - local.y * sin, local.x * sin + local.y * cos);
        }

        public readonly float2 VelocityAt(float2 world)
        {
            float2 arm = world - Position;
            return Velocity + new float2(-arm.y, arm.x) * AngularVelocity;
        }
    }
}
