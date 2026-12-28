using System.Collections.Generic;

namespace _Project.Levels
{
    /// <summary>What the level rules need to know about a shape: its convex parts and its price in fragments.</summary>
    public sealed class ShapeFootprint
    {
        public ShapeFootprint(IReadOnlyList<Point2[]> parts, int fragmentCount)
        {
            Parts = parts;
            FragmentCount = fragmentCount;
        }

        public IReadOnlyList<Point2[]> Parts { get; }

        public int FragmentCount { get; }
    }
}
