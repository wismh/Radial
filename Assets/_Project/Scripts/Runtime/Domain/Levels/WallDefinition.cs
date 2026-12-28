namespace _Project.Levels
{
    /// <summary>Dark indestructible wall. Harmless to the balloon, solid for the hole and for fragments.</summary>
    public sealed class WallDefinition
    {
        public WallDefinition(Point2 center, Point2 size, float rotation)
        {
            Center = center;
            Size = size;
            Rotation = rotation;
        }

        public Point2 Center { get; }

        public Point2 Size { get; }

        /// <summary>Degrees, counter-clockwise.</summary>
        public float Rotation { get; }
    }
}
