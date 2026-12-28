namespace _Project.Scoring
{
    public sealed class ScoreCounter
    {
        public const int PerFragment = 1;
        public const int PerObstacle = 5;
        public const int PerBlock = 50;

        public int Score { get; private set; }

        public void Reset() => Score = 0;

        public void Add(int points) => Score += points;
    }
}
