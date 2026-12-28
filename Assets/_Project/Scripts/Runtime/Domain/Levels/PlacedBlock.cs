namespace _Project.Levels
{
    /// <summary>A block at its place in a level.</summary>
    public readonly struct PlacedBlock
    {
        public PlacedBlock(BlockDefinition block, float bottom)
        {
            Block = block;
            Bottom = bottom;
        }

        public BlockDefinition Block { get; }

        public float Bottom { get; }

        public float Top => Bottom + Block.Height;
    }
}
