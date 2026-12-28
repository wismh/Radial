using MyToolkit.Save;

namespace _Project.Save
{
    /// <summary>Which level is next and the records of the finished ones.</summary>
    public sealed class PlayerProgress
    {
        private readonly ISaveService<GameSaveState> _save;

        public PlayerProgress(ISaveService<GameSaveState> save) => _save = save;

        public int LevelIndex => _save.State.LevelIndex;

        public int BestScore(int levelIndex) =>
            _save.State.BestScores.TryGetValue(levelIndex, out int best) ? best : 0;

        /// <returns>True when the score is a new record of the level.</returns>
        public bool CompleteLevel(int levelIndex, int score)
        {
            bool isRecord = score > BestScore(levelIndex);

            if (isRecord)
            {
                _save.State.BestScores[levelIndex] = score;
            }

            _save.State.LevelIndex = levelIndex + 1;
            _save.RequestSave();
            return isRecord;
        }
    }
}
