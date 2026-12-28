namespace _Project.Levels
{
    /// <summary>
    /// Builds a level from its index and nothing else, so retrying a level always gives the same combination.
    /// </summary>
    public interface ILevelSource
    {
        LevelPlan Build(int levelIndex);
    }
}
