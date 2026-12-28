namespace _Project.Obstacles
{
    /// <summary>How an obstacle ended.</summary>
    public readonly struct ObstacleOutcome
    {
        public ObstacleOutcome(int block, bool isFullyAbsorbed)
        {
            Block = block;
            IsFullyAbsorbed = isFullyAbsorbed;
        }

        public int Block { get; }

        public bool IsFullyAbsorbed { get; }
    }
}
