using System.Collections;
using System.IO;
using _Project.Balloon;
using _Project.Hole;
using _Project.Run;
using _Project.Save;
using _Project.Simulation;
using _Project.World;
using NUnit.Framework;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Zenject;

namespace _Project.Tests
{
    /// <summary>The real scene with the real installers, played through a virtual mouse.</summary>
    public sealed class GameTests
    {
        private const string Backup = ".before-tests";

        private Mouse _mouse;
        private InputSettings.BackgroundBehavior _background;
        private InputSettings.EditorInputBehaviorInPlayMode _editorInput;
        private DiContainer _container;

        private static string SavePath => Path.Combine(Application.persistentDataPath, GameSaveInstaller.SaveFileName);

        private RunSession Session => _container.Resolve<RunSession>();

        private GameFlow Flow => _container.Resolve<GameFlow>();

        private PlayerProgress Progress => _container.Resolve<PlayerProgress>();

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            HideSave();
            DestroyProjectContext();
            ListenWithoutFocus();
            _mouse = InputSystem.AddDevice<Mouse>("Test mouse");
            yield return SceneManager.LoadSceneAsync("MainScene");
            _container = Object.FindFirstObjectByType<SceneContext>().Container;
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            InputSystem.RemoveDevice(_mouse);
            InputSystem.settings.backgroundBehavior = _background;
            InputSystem.settings.editorInputBehaviorInPlayMode = _editorInput;
            DestroyProjectContext();
            yield return SceneManager.LoadSceneAsync("BootstrapScene");
            DestroyProjectContext();
            RestoreSave();
        }

        [UnityTest]
        public IEnumerator Touch_ReadyLevel_StartsTheRunAndMovesTheHole()
        {
            var hole = _container.Resolve<HoleController>();
            Assert.That(Session.Phase, Is.EqualTo(RunPhase.Ready));

            yield return Point(new Vector2(0.5f, 0.4f), true);
            yield return null;
            Assert.That(Session.Phase, Is.EqualTo(RunPhase.Playing));

            float before = hole.Position.x;
            yield return Point(new Vector2(0.7f, 0.4f), true);
            yield return new WaitForSecondsRealtime(0.3f);
            Assert.That(hole.Position.x, Is.GreaterThan(before + 1f));
        }

        [UnityTest]
        public IEnumerator Idle_BlockReachesTheBalloon_LosesAndRetriesTheSameLevel()
        {
            string plan = Describe();
            yield return Start();

            // The hole is taken aside at once: the block must reach the balloon untouched in the middle.
            yield return Point(new Vector2(0f, 0f), true);
            yield return WaitFor(RunPhase.Lost, 20f);

            Flow.LoadCurrentLevel();
            Assert.That(Session.Phase, Is.EqualTo(RunPhase.Ready));
            Assert.That(Session.LevelIndex, Is.Zero);
            Assert.That(Describe(), Is.EqualTo(plan));
        }

        [UnityTest]
        public IEnumerator Finish_Level_OpensTheNextOneAndSaves()
        {
            yield return Start();
            Session.Travel(10000f);
            Assert.That(Session.Phase, Is.EqualTo(RunPhase.Finished));
            Assert.That(Progress.LevelIndex, Is.EqualTo(1));
            yield return new WaitForSecondsRealtime(0.5f);

            Flow.LoadCurrentLevel();
            Assert.That(Session.LevelIndex, Is.EqualTo(1));
            Assert.That(Session.Phase, Is.EqualTo(RunPhase.Ready));
        }

        [UnityTest]
        public IEnumerator Pause_Playing_FreezesTheWorld()
        {
            var camera = _container.Resolve<GameCamera>();
            yield return Start();
            Flow.Pause();
            float height = camera.View.Center.y;
            yield return new WaitForSecondsRealtime(0.2f);
            Assert.That(camera.View.Center.y, Is.EqualTo(height));

            Flow.Resume();
            yield return new WaitForSecondsRealtime(0.3f);
            Assert.That(camera.View.Center.y, Is.GreaterThan(height));
        }

        [UnityTest]
        public IEnumerator Drag_IntoADarkWall_HoleGoesThrough()
        {
            var hole = _container.Resolve<HoleController>();
            yield return Start();
            float2 position = hole.Position;
            var wall = new WallSegment(position + new float2(1.6f, 0f), new float2(0.4f, 40f), 0f);
            _container.Resolve<WallField>().Add(int.MaxValue, wall);
            yield return Point(new Vector2(0.9f, 0.4f), true);
            yield return new WaitForSecondsRealtime(0.4f);
            Assert.That(hole.Position.x, Is.GreaterThan(position.x + 2.5f));
        }

        private IEnumerator Start()
        {
            yield return Point(new Vector2(0.5f, 0.4f), true);
            yield return null;
            Assert.That(Session.Phase, Is.EqualTo(RunPhase.Playing));
        }

        private IEnumerator WaitFor(RunPhase phase, float seconds)
        {
            float end = Time.realtimeSinceStartup + seconds;

            while (Session.Phase != phase && Time.realtimeSinceStartup < end)
            {
                yield return null;
            }

            Assert.That(Session.Phase, Is.EqualTo(phase));
        }

        private IEnumerator Point(Vector2 viewport, bool isDown)
        {
            using (StateEvent.From(_mouse, out InputEventPtr state))
            {
                _mouse.position.WriteValueIntoEvent(Vector2.Scale(viewport, new Vector2(Screen.width, Screen.height)), state);
                _mouse.leftButton.WriteValueIntoEvent(isDown ? 1f : 0f, state);
                InputSystem.QueueEvent(state);
            }

            yield return null;
        }

        /// <summary>The tests run while the person works in another window.</summary>
        private void ListenWithoutFocus()
        {
            _background = InputSystem.settings.backgroundBehavior;
            _editorInput = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        }

        private string Describe()
        {
            var text = new System.Text.StringBuilder();

            foreach (Levels.PlacedBlock block in _container.Resolve<Levels.ILevelSource>().Build(Progress.LevelIndex).Blocks)
            {
                text.Append(block.Block.Id).Append('@').Append(block.Bottom).Append(' ');
            }

            return text.ToString();
        }

        // The tests finish levels and must not touch the progress of the person who runs them.
        private static void HideSave()
        {
            if (File.Exists(SavePath) && !File.Exists(SavePath + Backup))
            {
                File.Move(SavePath, SavePath + Backup);
            }
        }

        private static void RestoreSave()
        {
            File.Delete(SavePath);

            if (File.Exists(SavePath + Backup))
            {
                File.Move(SavePath + Backup, SavePath);
            }
        }

        private static void DestroyProjectContext()
        {
            if (ProjectContext.HasInstance)
            {
                Object.DestroyImmediate(ProjectContext.Instance.gameObject);
            }
        }
    }
}
