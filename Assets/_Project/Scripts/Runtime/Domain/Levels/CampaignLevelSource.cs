using System.Collections.Generic;
using System.Linq;

namespace _Project.Levels
{
    /// <summary>Static levels in the order they are listed.</summary>
    public sealed class CampaignLevelSource : ILevelSource
    {
        private readonly ILevelContent _content;

        public CampaignLevelSource(ILevelContent content) => _content = content;

        public int LevelCount => _content.Campaign.Levels.Count;

        public LevelPlan Build(int levelIndex)
        {
            Dictionary<string, BlockDefinition> library = _content.Blocks.ToDictionary(block => block.Id);
            BlockDefinition[] blocks = _content.Campaign.Levels[levelIndex].Select(id => library[id]).ToArray();
            return new LevelPlan(levelIndex, blocks);
        }
    }
}
