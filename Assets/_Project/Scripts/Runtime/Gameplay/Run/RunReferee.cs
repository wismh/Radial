using System;
using _Project.Feel;
using _Project.Hole;
using _Project.Hud;
using _Project.Obstacles;
using _Project.Scoring;
using _Project.Simulation;
using _Project.World;
using Unity.Mathematics;
using UnityEngine;
using Zenject;

namespace _Project.Run
{
    /// <summary>
    /// Applies the rules to what happened in the world: score, the warning, the loss. Turns results into feel
    /// events; how they feel is not decided here.
    /// </summary>
    public sealed class RunReferee : IInitializable, IDisposable
    {
        private readonly GameplayConfig _config;
        private readonly RunSession _session;
        private readonly ScoreCounter _score;
        private readonly PopupBatcher _popups;
        private readonly ScorePopups _numbers;
        private readonly HoleController _hole;
        private readonly SkyView _sky;
        private readonly ObstacleSystem _obstacles;
        private readonly LevelStage _stage;
        private readonly FeelDirector _feel;
        private readonly Cooldown _threatCooldown = new(0.3f);
        private readonly Cooldown _touchCooldown = new(0.05f);
        private readonly Cooldown _clearCooldown = new(0.07f);

        public RunReferee(
            GameplayConfig config,
            RunSession session,
            ScoreCounter score,
            PopupBatcher popups,
            ScorePopups numbers,
            HoleController hole,
            SkyView sky,
            ObstacleSystem obstacles,
            LevelStage stage,
            FeelDirector feel)
        {
            _config = config;
            _session = session;
            _score = score;
            _popups = popups;
            _numbers = numbers;
            _hole = hole;
            _sky = sky;
            _obstacles = obstacles;
            _stage = stage;
            _feel = feel;
        }

        /// <summary>0..1, how close the nearest dangerous fragment is to the balloon.</summary>
        public float Fear { get; private set; }

        public void Initialize()
        {
            _obstacles.Touched += OnObstacleTouched;
            _obstacles.Finished += OnObstacleFinished;
            _stage.BlockCleared += OnBlockCleared;
        }

        public void Dispose()
        {
            _obstacles.Touched -= OnObstacleTouched;
            _obstacles.Finished -= OnObstacleFinished;
            _stage.BlockCleared -= OnBlockCleared;
        }

        public void Reset()
        {
            _score.Reset();
            _popups.Reset();
            Fear = 0f;
        }

        public void Judge(in StepResult step, float travelled, float dt)
        {
            _threatCooldown.Tick(dt);
            _touchCooldown.Tick(dt);
            _clearCooldown.Tick(dt);

            bool isPlaying = _session.Phase == RunPhase.Playing;
            Fear = isPlaying ? 1f - Mathf.Clamp01(step.ThreatDistance / _config.ThreatDistance) : 0f;

            if (!isPlaying)
            {
                return;
            }

            _score.Add(step.Absorbed * ScoreCounter.PerFragment);
            _popups.Add(step.Absorbed * ScoreCounter.PerFragment);
            Warn(step);

            if (step.BalloonHit)
            {
                _session.Lose();
            }

            _session.Travel(travelled);
        }

        private void Warn(in StepResult step)
        {
            if (Fear > 0f && _threatCooldown.TryUse())
            {
                _feel.React(FeelEvent.BalloonThreatened, step.ThreatPosition);
            }
        }

        private void OnObstacleTouched(float2 position)
        {
            if (_touchCooldown.TryUse())
            {
                _feel.React(FeelEvent.FirstTouch, position);
            }
        }

        private void OnObstacleFinished(ObstacleOutcome outcome)
        {
            if (!outcome.IsFullyAbsorbed || _session.Phase != RunPhase.Playing)
            {
                return;
            }

            _score.Add(ScoreCounter.PerObstacle);
            _numbers.AddObstacle(ScoreCounter.PerObstacle);

            // A wall of tiles ends in one moment: ten chimes at once would be one loud click.
            if (_clearCooldown.TryUse())
            {
                _feel.React(FeelEvent.ObstacleCleared, _hole.Position);
            }
        }

        private void OnBlockCleared()
        {
            if (_session.Phase != RunPhase.Playing)
            {
                return;
            }

            _score.Add(ScoreCounter.PerBlock);
            _numbers.ShowBlock(ScoreCounter.PerBlock, _hole.Position);
            _sky.SendWave(_hole.Position);
            _feel.React(FeelEvent.BlockCleared, _hole.Position);
        }
    }
}
