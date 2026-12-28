using _Project.Balloon;
using _Project.Controls;
using _Project.Feel;
using _Project.Fragments;
using _Project.Hole;
using _Project.Levels;
using _Project.Obstacles;
using _Project.Simulation;
using _Project.World;
using Unity.Mathematics;
using UnityEngine;
using Zenject;

namespace _Project.Run
{
    /// <summary>
    /// Order of one frame, and nothing else: the rules are in <see cref="RunReferee"/>, the movement in the systems.
    /// Physics is stepped from here too, so bodies, hole and fragments always see the same moment.
    /// </summary>
    public sealed class RunLoop : ITickable
    {
        private const float MaxStep = 1f / 60f;
        private const float ClimbChangeTime = 0.25f;

        // The first block peeks into the screen before the start, so the player sees what is coming.
        private const float FirstBlockVisible = 2.5f;
        private const float HoleAboveBalloon = 3.2f;

        private readonly GameplayConfig _config;
        private readonly WorldClock _clock;
        private readonly IHoleInput _input;
        private readonly GameCamera _camera;
        private readonly HoleController _hole;
        private readonly LevelStage _stage;
        private readonly ObstacleSystem _obstacles;
        private readonly FragmentSimulation _fragments;
        private readonly WallField _walls;
        private readonly RunSession _session;
        private readonly RunReferee _referee;
        private readonly IntakeMeter _intake;
        private readonly RunPresenter _presenter;
        private readonly BalloonView _balloon;

        private float _climbed;
        private float _climbShare;

        public RunLoop(
            GameplayConfig config,
            WorldClock clock,
            IHoleInput input,
            GameCamera camera,
            HoleController hole,
            LevelStage stage,
            ObstacleSystem obstacles,
            FragmentSimulation fragments,
            WallField walls,
            RunSession session,
            RunReferee referee,
            IntakeMeter intake,
            RunPresenter presenter,
            BalloonView balloon)
        {
            _config = config;
            _clock = clock;
            _input = input;
            _camera = camera;
            _hole = hole;
            _stage = stage;
            _obstacles = obstacles;
            _fragments = fragments;
            _walls = walls;
            _session = session;
            _referee = referee;
            _intake = intake;
            _presenter = presenter;
            _balloon = balloon;
        }

        /// <summary>Puts everything to the start of a level.</summary>
        public void Begin(LevelPlan plan)
        {
            _climbed = 0f;
            _climbShare = 0f;
            _camera.MoveTo(0f);
            _clock.Reset();
            _intake.Reset();
            _referee.Reset();
            _presenter.Reset();
            PlaceBalloon();
            _hole.Place(_balloon.Position + new float2(0f, HoleAboveBalloon));

            ViewBounds view = _camera.View;
            _stage.Load(plan, view.Top - FirstBlockVisible);
            _stage.Step(view);
            _session.Prepare(plan.LevelIndex, _stage.Top - _balloon.Position.y);
        }

        public void Tick()
        {
            float dt = _clock.Advance(Time.unscaledDeltaTime);
            int absorbed = 0;

            if (dt > 0f && _session.Phase != RunPhase.Ready)
            {
                _hole.Steer(_input.Drag * (_camera.UnitsPerPixel * _config.DragMultiplier));
                int steps = Mathf.CeilToInt(dt / MaxStep - 0.001f);

                for (int i = 0; i < steps; i++)
                {
                    absorbed += Step(dt / steps);
                }
            }

            _intake.Tick(dt, absorbed);
            PlaceBalloon();
            _presenter.Present(dt);
        }

        private int Step(float dt)
        {
            float climbTarget = _session.Phase == RunPhase.Lost ? 0f : 1f;
            _climbShare = Smoothing.Towards(_climbShare, climbTarget, dt, ClimbChangeTime);
            float rise = _config.ClimbSpeed * _climbShare * dt;
            _climbed += rise;
            _camera.MoveTo(_climbed);
            PlaceBalloon();

            ViewBounds view = _camera.View;
            _hole.Step(view, rise, _walls, dt);
            _stage.Step(view);

            _obstacles.Drive(view, _balloon.Position, dt);
            Physics2D.Simulate(dt);
            _obstacles.SendPoses();

            StepResult result = _fragments.Step(CreateInput(view, dt), _config.Fragments, _walls.Walls);
            _obstacles.Settle(_hole.Position, dt);
            _referee.Judge(result, view, _climbed, dt);
            return result.Absorbed;
        }

        private StepInput CreateInput(in ViewBounds view, float dt) => new()
        {
            Hole = _hole.FieldIn(view),
            Balloon = _balloon.Hitbox,
            LostBelow = view.Bottom - 1f,
            DeltaTime = dt,
        };

        private void PlaceBalloon()
        {
            ViewBounds view = _camera.View;
            _balloon.Place(new Vector2(0f, Mathf.Lerp(view.Bottom, view.Top, _config.BalloonHeight)));
        }
    }
}
