using Unity.Mathematics;

namespace _Project.Simulation
{
    /// <summary>What happened to fragments in one step.</summary>
    public struct StepResult
    {
        public int Captured;
        public int Absorbed;
        public bool BalloonHit;

        /// <summary>Gap between the balloon and the closest dangerous fragment.</summary>
        public float ThreatDistance;
        public float2 ThreatPosition;
    }
}
