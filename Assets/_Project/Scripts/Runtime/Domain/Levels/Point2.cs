namespace _Project.Levels
{
    /// <summary>Engine-free 2D point. World units: 10 units are one screen width.</summary>
    public readonly struct Point2
    {
        public Point2(float x, float y)
        {
            X = x;
            Y = y;
        }

        public float X { get; }

        public float Y { get; }

        public override string ToString() => $"({X:0.##}, {Y:0.##})";
    }
}
