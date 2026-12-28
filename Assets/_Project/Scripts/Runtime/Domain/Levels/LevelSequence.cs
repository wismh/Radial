namespace _Project.Levels
{
    /// <summary>Campaign first, then generated levels forever.</summary>
    public sealed class LevelSequence : ILevelSource
    {
        private readonly CampaignLevelSource _campaign;
        private readonly GeneratedLevelSource _generated;

        public LevelSequence(CampaignLevelSource campaign, GeneratedLevelSource generated)
        {
            _campaign = campaign;
            _generated = generated;
        }

        public LevelPlan Build(int levelIndex)
        {
            ILevelSource source = levelIndex < _campaign.LevelCount ? _campaign : _generated;
            return source.Build(levelIndex);
        }
    }
}
