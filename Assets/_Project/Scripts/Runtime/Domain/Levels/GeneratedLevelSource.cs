using System;
using System.Collections.Generic;
using System.Linq;

namespace _Project.Levels
{
    /// <summary>
    /// Endless levels: random templates are played one after another, each step takes a random block of its
    /// difficulty, until the level is long enough. The level index is the only seed.
    /// </summary>
    public sealed class GeneratedLevelSource : ILevelSource
    {
        public const float BaseLength = 150f;
        public const float LengthPerLevel = 5f;
        public const float MaxLength = 220f;

        private readonly ILevelContent _content;

        public GeneratedLevelSource(ILevelContent content) => _content = content;

        public static float TargetLength(int levelIndex) =>
            Math.Min(BaseLength + LengthPerLevel * levelIndex, MaxLength);

        public LevelPlan Build(int levelIndex)
        {
            var random = new SeededRandom(levelIndex);
            ILookup<Difficulty, BlockDefinition> library = _content.Blocks
                .OrderBy(block => block.Id, StringComparer.Ordinal)
                .ToLookup(block => block.Difficulty);

            float target = TargetLength(levelIndex);
            float length = 0f;
            var picked = new List<BlockDefinition>();

            while (length < target)
            {
                LevelTemplate template = _content.Templates[random.Next(_content.Templates.Count)];

                foreach (Difficulty step in template.Steps)
                {
                    BlockDefinition block = Pick(library[step], picked, random);
                    picked.Add(block);
                    length += block.Height + LevelPlan.Gap;

                    if (length >= target)
                    {
                        break;
                    }
                }
            }

            return new LevelPlan(levelIndex, picked);
        }

        private static BlockDefinition Pick(
            IEnumerable<BlockDefinition> category, List<BlockDefinition> picked, SeededRandom random)
        {
            BlockDefinition previous = picked.Count > 0 ? picked[picked.Count - 1] : null;
            BlockDefinition[] all = category.ToArray();
            BlockDefinition[] fresh = all.Where(block => block != previous).ToArray();
            BlockDefinition[] choice = fresh.Length > 0 ? fresh : all;
            return choice[random.Next(choice.Length)];
        }
    }
}
