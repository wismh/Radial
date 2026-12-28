using System;
using System.Threading;
using _Project.Balloon;
using _Project.Controls;
using _Project.Feel;
using _Project.Hole;
using _Project.Hud;
using _Project.Levels;
using _Project.Save;
using _Project.Scoring;
using _Project.World;
using Cysharp.Threading.Tasks;
using MyToolkit.ApplicationLifecycle;
using MyToolkit.Audio;
using MyToolkit.UI;
using Zenject;

namespace _Project.Run
{
    /// <summary>
    /// From level to level: start on the first touch, retry the same combination after a loss, go on after the finish.
    /// </summary>
    public sealed class GameFlow : IInitializable, ITickable, IDisposable
    {
        private const float LossScreenDelay = 0.9f;
        private const float FinishScreenDelay = 1.6f;

        private readonly RunLoop _loop;
        private readonly RunSession _session;
        private readonly ILevelSource _levels;
        private readonly ScoreCounter _score;
        private readonly PlayerProgress _progress;
        private readonly IHoleInput _input;
        private readonly HoleController _hole;
        private readonly BalloonView _balloon;
        private readonly SkyView _sky;
        private readonly WorldClock _clock;
        private readonly FeelDirector _feel;
        private readonly FeelProfile _profile;
        private readonly IMusicPlayer _music;
        private readonly IScreenManager _screens;
        private readonly LifeController _life;
        private readonly CancellationTokenSource _lifetime = new();

        public GameFlow(
            RunLoop loop,
            RunSession session,
            ILevelSource levels,
            ScoreCounter score,
            PlayerProgress progress,
            IHoleInput input,
            HoleController hole,
            BalloonView balloon,
            SkyView sky,
            WorldClock clock,
            FeelDirector feel,
            FeelProfile profile,
            IMusicPlayer music,
            IScreenManager screens,
            LifeController life)
        {
            _loop = loop;
            _session = session;
            _levels = levels;
            _score = score;
            _progress = progress;
            _input = input;
            _hole = hole;
            _balloon = balloon;
            _sky = sky;
            _clock = clock;
            _feel = feel;
            _profile = profile;
            _music = music;
            _screens = screens;
            _life = life;
        }

        /// <summary>The last finished level beat its record.</summary>
        public bool IsNewBest { get; private set; }

        public void Initialize()
        {
            _session.PhaseChanged += OnPhaseChanged;
            _life.OnPause += Pause;
            _music.PlayMusic(_profile.Music);
            LoadCurrentLevel();
        }

        public void Dispose()
        {
            _session.PhaseChanged -= OnPhaseChanged;
            _life.OnPause -= Pause;
            _lifetime.Cancel();
            _lifetime.Dispose();
        }

        public void Tick()
        {
            if (_session.Phase == RunPhase.Ready && !_clock.IsPaused && _input.Pressed)
            {
                _session.Start();
            }
        }

        /// <summary>After a loss it is the same level, after a finish it is the next one.</summary>
        public void LoadCurrentLevel()
        {
            LevelPlan plan = _levels.Build(_progress.LevelIndex);
            _screens.CloseAllScreens().Forget();
            _sky.SetLevel(plan.LevelIndex);
            _loop.Begin(plan);
            _screens.OpenScreen<StartScreen>().Forget();
        }

        public void Pause()
        {
            bool canPause = _session.Phase is RunPhase.Ready or RunPhase.Playing && !_clock.IsPaused;

            if (canPause)
            {
                _clock.IsPaused = true;
                _screens.OpenScreen<PauseScreen>().Forget();
            }
        }

        public void Resume()
        {
            _clock.IsPaused = false;
            _screens.CloseScreen<PauseScreen>().Forget();
        }

        private void OnPhaseChanged(RunPhase phase)
        {
            switch (phase)
            {
                case RunPhase.Playing:
                    _screens.CloseScreen<StartScreen>().Forget();
                    break;
                case RunPhase.Lost:
                    Lose();
                    break;
                case RunPhase.Finished:
                    Finish();
                    break;
            }
        }

        private void Lose()
        {
            if (_session.LossReason == LossReason.BalloonHit)
            {
                _balloon.Pop();
                _feel.React(FeelEvent.LostByHit, _balloon.Position);
            }
            else
            {
                _hole.Collapse();
                _feel.React(FeelEvent.LostByHole, _hole.Position);
            }

            OpenLater<LoseScreen>(LossScreenDelay).Forget();
        }

        private void Finish()
        {
            IsNewBest = _progress.CompleteLevel(_session.LevelIndex, _score.Score);
            _hole.Feast();
            _feel.React(FeelEvent.Finished, _balloon.Position);
            OpenLater<FinishScreen>(FinishScreenDelay).Forget();
        }

        private async UniTaskVoid OpenLater<TScreen>(float seconds) where TScreen : BaseScreen
        {
            RunPhase phase = _session.Phase;
            await UniTask.Delay(TimeSpan.FromSeconds(seconds), cancellationToken: _lifetime.Token);

            if (_session.Phase == phase)
            {
                await _screens.OpenScreen<TScreen>();
            }
        }
    }
}
