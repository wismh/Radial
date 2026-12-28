namespace _Project.Simulation
{
    public struct StepInput
    {
        public HoleField Hole;
        public BalloonShape Balloon;

        /// <summary>Fragments below this height are gone for good.</summary>
        public float LostBelow;
        public float DeltaTime;
    }
}
