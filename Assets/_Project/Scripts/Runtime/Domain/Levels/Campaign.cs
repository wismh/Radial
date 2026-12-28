using System.Collections.Generic;

namespace _Project.Levels
{
    /// <summary>Hand-made levels: each one is a fixed list of block ids.</summary>
    public sealed class Campaign
    {
        public Campaign(IReadOnlyList<IReadOnlyList<string>> levels) => Levels = levels;

        public IReadOnlyList<IReadOnlyList<string>> Levels { get; }
    }
}
