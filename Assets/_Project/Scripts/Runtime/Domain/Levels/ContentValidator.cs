using System.Collections.Generic;
using System.Linq;

namespace _Project.Levels
{
    /// <summary>Checks the whole library: every block, and that campaign and templates refer to existing content.</summary>
    public sealed class ContentValidator
    {
        private readonly BlockValidator _blocks;

        public ContentValidator(BlockValidator blocks) => _blocks = blocks;

        public IReadOnlyList<string> Validate(ILevelContent content)
        {
            var errors = new List<string>();

            foreach (BlockDefinition block in content.Blocks)
            {
                errors.AddRange(_blocks.Validate(block).Select(error => $"block '{block.Id}': {error}"));
            }

            foreach (IGrouping<string, BlockDefinition> copies in content.Blocks.GroupBy(block => block.Id))
            {
                if (copies.Count() > 1)
                {
                    errors.Add($"block id '{copies.Key}' is used {copies.Count()} times");
                }
            }

            ValidateCampaign(content, errors);
            ValidateTemplates(content, errors);
            return errors;
        }

        private static void ValidateCampaign(ILevelContent content, List<string> errors)
        {
            var known = new HashSet<string>(content.Blocks.Select(block => block.Id));

            for (int i = 0; i < content.Campaign.Levels.Count; i++)
            {
                IReadOnlyList<string> level = content.Campaign.Levels[i];

                if (level.Count == 0)
                {
                    errors.Add($"campaign level {i + 1} is empty");
                }

                errors.AddRange(level
                    .Where(id => !known.Contains(id))
                    .Select(id => $"campaign level {i + 1}: unknown block '{id}'"));
            }
        }

        private static void ValidateTemplates(ILevelContent content, List<string> errors)
        {
            var available = new HashSet<Difficulty>(content.Blocks.Select(block => block.Difficulty));

            if (content.Templates.Count == 0)
            {
                errors.Add("no level templates");
            }

            foreach (LevelTemplate template in content.Templates)
            {
                if (template.Steps.Count == 0)
                {
                    errors.Add($"template '{template.Id}' is empty");
                }

                errors.AddRange(template.Steps
                    .Where(step => !available.Contains(step))
                    .Distinct()
                    .Select(step => $"template '{template.Id}': no {step} blocks"));
            }
        }
    }
}
