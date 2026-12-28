using System;

namespace _Project.Run
{
    /// <summary>
    /// One attempt at a level: Ready, Playing, then Lost or Finished. The first outcome wins, later ones are ignored:
    /// a hit in the same frame as the finish must not take the victory away.
    /// </summary>
    public sealed class RunSession : IRunState
    {
        private float _length = 1f;

        public event Action<RunPhase> PhaseChanged;

        public RunPhase Phase { get; private set; } = RunPhase.Ready;

        public LossReason LossReason { get; private set; }

        public int LevelIndex { get; private set; }

        public float Progress { get; private set; }

        public void Prepare(int levelIndex, float length)
        {
            if (length <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(length), length, "Level length must be positive.");
            }

            LevelIndex = levelIndex;
            LossReason = LossReason.None;
            Progress = 0f;
            _length = length;
            Enter(RunPhase.Ready);
        }

        public void Start()
        {
            if (Phase != RunPhase.Ready)
            {
                throw new InvalidOperationException($"Cannot start a run that is {Phase}.");
            }

            Enter(RunPhase.Playing);
        }

        public void Travel(float distance)
        {
            if (Phase != RunPhase.Playing)
            {
                return;
            }

            Progress = Math.Clamp(distance / _length, 0f, 1f);

            if (Progress >= 1f)
            {
                Enter(RunPhase.Finished);
            }
        }

        public void Lose(LossReason reason)
        {
            if (Phase != RunPhase.Playing)
            {
                return;
            }

            LossReason = reason;
            Enter(RunPhase.Lost);
        }

        private void Enter(RunPhase phase)
        {
            Phase = phase;
            PhaseChanged?.Invoke(phase);
        }
    }
}
