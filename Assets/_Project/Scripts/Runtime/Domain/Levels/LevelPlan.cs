using System.Collections.Generic;

namespace _Project.Levels
{
    /// <summary>Finished layout of a level: blocks stacked upwards with a breather between them.</summary>
    public sealed class LevelPlan
    {
        /// <summary>Empty space between blocks: about half a second of rest.</summary>
        public const float Gap = 1.4f;

        private readonly PlacedBlock[] _blocks;

        public LevelPlan(int levelIndex, IReadOnlyList<BlockDefinition> blocks)
        {
            LevelIndex = levelIndex;
            _blocks = new PlacedBlock[blocks.Count];
            float bottom = 0f;

            for (int i = 0; i < blocks.Count; i++)
            {
                _blocks[i] = new PlacedBlock(blocks[i], bottom);
                bottom += blocks[i].Height + Gap;
            }

            Length = bottom;
        }

        public int LevelIndex { get; }

        public IReadOnlyList<PlacedBlock> Blocks => _blocks;

        public float Length { get; }
    }
}
