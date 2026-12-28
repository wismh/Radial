using System.Collections.Generic;

namespace _Project.Levels
{
    /// <summary>Order of difficulties a generated level follows, e.g. Easy, Medium, Easy.</summary>
    public sealed class LevelTemplate
    {
        public LevelTemplate(string id, IReadOnlyList<Difficulty> steps)
        {
            Id = id;
            Steps = steps;
        }

        public string Id { get; }

        public IReadOnlyList<Difficulty> Steps { get; }
    }
}
