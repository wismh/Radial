using System;

namespace _Project.Run
{
    /// <summary>Read-only side of the run for views.</summary>
    public interface IRunState
    {
        event Action<RunPhase> PhaseChanged;

        RunPhase Phase { get; }

        LossReason LossReason { get; }

        int LevelIndex { get; }

        /// <summary>0..1</summary>
        float Progress { get; }
    }
}
