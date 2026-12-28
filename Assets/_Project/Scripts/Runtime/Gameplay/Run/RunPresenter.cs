using _Project.Balloon;
using _Project.Feel;
using _Project.Fragments;
using _Project.Hole;
using _Project.Hud;
using _Project.Levels;
using _Project.World;
using Unity.Mathematics;
using UnityEngine;

namespace _Project.Run
{
    /// <summary>Shows the state of the world once per frame, after all steps. Changes nothing in it.</summary>
    public sealed class RunPresenter
    {
        private const float CalmLens = 0.35f;
        private const float FeedingLens = 0.75f;

        private readonly GameCamera _camera;
        private readonly CameraFeel _cameraFeel;
        private readonly SkyView _sky;
        private readonly HoleController _hole;
        private readonly HoleView _holeView;
        private readonly BalloonView _balloon;
        private readonly FragmentRenderer _fragments;
        private readonly ScorePopups _popups;
        private readonly IntakeMeter _intake;
        private readonly IntakeAudio _intakeAudio;
        private readonly HapticScheduler _haptics;
        private readonly FeelDirector _feel;
        private readonly RunReferee _referee;

        public RunPresenter(
            GameCamera camera,
            CameraFeel cameraFeel,
            SkyView sky,
            HoleController hole,
            HoleView holeView,
            BalloonView balloon,
            FragmentRenderer fragments,
            ScorePopups popups,
            IntakeMeter intake,
            IntakeAudio intakeAudio,
            HapticScheduler haptics,
            FeelDirector feel,
            RunReferee referee)
        {
            _camera = camera;
            _cameraFeel = cameraFeel;
            _sky = sky;
            _hole = hole;
            _holeView = holeView;
            _balloon = balloon;
            _fragments = fragments;
            _popups = popups;
            _intake = intake;
            _intakeAudio = intakeAudio;
            _haptics = haptics;
            _feel = feel;
            _referee = referee;
        }

        public void Reset()
        {
            _cameraFeel.Reset();
            _popups.Clear();
            _balloon.ResetState();
        }

        public void Present(float dt)
        {
            float intake = _intake.Value;
            _feel.Tick(dt);
            _haptics.Tick(dt, intake);
            _intakeAudio.Tick(dt, intake);
            _cameraFeel.Tick(dt, intake);
            _camera.Render(_cameraFeel.Offset, _cameraFeel.Degrees, _cameraFeel.Zoom);

            float lens = Mathf.Lerp(CalmLens, FeedingLens, intake) * _hole.Size;
            float halfWidth = Mathf.Max(PlayField.HalfWidth, _camera.HalfHeight * Screen.width / Screen.height);
            _sky.Render(_camera.View, halfWidth, _hole.Position, lens, dt);
            _holeView.Render(_hole, intake, _referee.ExitAlarm, dt);
            _balloon.Render(_referee.Fear, dt);
            _fragments.Render(_hole.Position, _camera.View.Center);
            _popups.Tick(dt, _hole.Position);
        }
    }
}
