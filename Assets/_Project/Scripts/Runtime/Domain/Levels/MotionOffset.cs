namespace _Project.Levels
{
    /// <summary>Displacement of an obstacle from its place in the block.</summary>
    public readonly struct MotionOffset
    {
        public MotionOffset(float x, float y, float degrees)
        {
            X = x;
            Y = y;
            Degrees = degrees;
        }

        public float X { get; }

        public float Y { get; }

        public float Degrees { get; }
    }
}
