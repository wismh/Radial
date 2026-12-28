using System;
using System.Collections.Generic;

namespace _Project.Save
{
    [Serializable]
    public sealed class GameSaveState
    {
        public int Version { get; set; }

        /// <summary>Level to play now, from zero.</summary>
        public int LevelIndex { get; set; }

        public Dictionary<int, int> BestScores { get; set; } = new();

        public bool IsSoundOn { get; set; } = true;

        public bool IsVibrationOn { get; set; } = true;

        public bool IsShakeOn { get; set; } = true;
    }
}
