using System.Collections.Generic;

namespace _Project.Levels
{
    /// <summary>Port to the level library. Both level kinds read the same blocks.</summary>
    public interface ILevelContent
    {
        IReadOnlyList<BlockDefinition> Blocks { get; }

        IReadOnlyList<LevelTemplate> Templates { get; }

        Campaign Campaign { get; }
    }
}
