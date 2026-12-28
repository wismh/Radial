using System;
using System.Collections.Generic;
using _Project.Balloon;
using _Project.Content;
using _Project.Controls;
using _Project.Feel;
using _Project.Fragments;
using _Project.Hole;
using _Project.Hud;
using _Project.Levels;
using _Project.Obstacles;
using _Project.Run;
using _Project.Save;
using _Project.Scoring;
using _Project.Simulation;
using _Project.World;
using MyToolkit.ParticleFx;
using MyToolkit.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace _Project.Bootstrap
{
    /// <summary>
    /// Composition root of the game scene: the only place that knows every module. Everything bound here reaches
    /// others through injection; [SerializeField] is left for a component's own children, assets and tuning.
    /// </summary>
    public sealed class RadialInstaller : MonoInstaller
    {
        [Header("Data")]
        [SerializeField] private GameplayConfig config;
        [SerializeField] private FeelProfile feel;
        [SerializeField] private ShapeCatalog shapes;
        [SerializeField] private InputActionAsset inputActions;
        [SerializeField] private FragmentMaterials materials;
        [SerializeField] private PopupPalette popupPalette;
        [Header("Prefabs")]
        [SerializeField] private ObstacleView obstaclePrefab;
        [SerializeField] private WallView wallPrefab;
        [SerializeField] private ScorePopupView popupPrefab;
        [SerializeField] private FxPrefab[] fxPrefabs;

        public override void InstallBindings()
        {
            BindLevels();
            BindWorld();
            BindFeel();
            BindHud();
            BindRun();
        }

        private void BindLevels()
        {
            Container.BindInterfacesAndSelfTo<ShapeCatalog>().FromInstance(shapes).AsSingle();
            Container.Bind<ILevelContent>().To<JsonLevelContent>().AsSingle();
            Container.Bind<CampaignLevelSource>().AsSingle();
            Container.Bind<GeneratedLevelSource>().AsSingle();
            Container.Bind<ILevelSource>().To<LevelSequence>().AsSingle();
        }

        private void BindWorld()
        {
            Container.BindInstance(config).AsSingle();
            Container.Bind<WorldClock>().AsSingle();
            Container.Bind<GameCamera>().FromComponentInHierarchy().AsSingle();
            Container.Bind<SkyView>().FromComponentInHierarchy().AsSingle();
            Container.Bind<BalloonView>().FromComponentInHierarchy().AsSingle();
            Container.Bind<HoleView>().FromComponentInHierarchy().AsSingle();
            Container.BindInterfacesTo<PointerHoleInput>().AsSingle().WithArguments(inputActions);
            Container.Bind<HoleController>().AsSingle().WithArguments(config.Hole);

            Container.BindInterfacesAndSelfTo<WallField>().AsSingle();
            Container.BindInterfacesAndSelfTo<FragmentSimulation>()
                .AsSingle()
                .WithArguments(config.FragmentCapacity, config.ObstacleCapacity);
            Container.BindInterfacesAndSelfTo<FragmentTumbler>().AsSingle();
            Container.BindInterfacesAndSelfTo<EdgeMeshLibrary>().AsSingle();
            Container.BindInterfacesAndSelfTo<FragmentRenderer>().AsSingle().WithArguments(materials);

            Container.Bind<ObstacleSystem>().AsSingle();
            Container.BindInterfacesAndSelfTo<LevelStage>().AsSingle();
            Container.BindMemoryPool<ObstacleView, ObstacleView.Pool>()
                .WithInitialSize(96)
                .FromComponentInNewPrefab(obstaclePrefab)
                .UnderTransformGroup("Obstacles");
            Container.BindMemoryPool<WallView, WallView.Pool>()
                .WithInitialSize(16)
                .FromComponentInNewPrefab(wallPrefab)
                .UnderTransformGroup("Walls");
        }

        private void BindFeel()
        {
            Container.BindInstance(feel).AsSingle();
            Container.Bind<IntakeMeter>().AsSingle();
            Container.Bind<CameraFeel>().AsSingle();
            Container.Bind<FeelDirector>().AsSingle();
            Container.BindInterfacesAndSelfTo<IntakeAudio>().AsSingle();
            Container.Bind<HapticScheduler>().AsSingle();
#if UNITY_ANDROID && !UNITY_EDITOR
            Container.BindInterfacesAndSelfTo<AndroidHaptics>().AsSingle();
#else
            Container.BindInterfacesAndSelfTo<LoggingHaptics>().AsSingle();
#endif

            var bindings = new List<ParticleFxPoolBinding<FxId>>();

            foreach (FxPrefab fx in fxPrefabs)
            {
                bindings.Add(new ParticleFxPoolBinding<FxId>(fx.Id, fx.Prefab, fx.PoolSize));
            }

            ParticleFxPoolsInstaller<FxId>.Install(Container, bindings, transform);
        }

        private void BindHud()
        {
            Container.BindInstance(popupPalette).AsSingle();
            Container.Bind<PopupBatcher>().AsSingle();
            Container.Bind<ScorePopups>().AsSingle();
            Container.BindMemoryPool<ScorePopupView, ScorePopupView.Pool>()
                .WithInitialSize(PopupBatcher.MaxVisible)
                .FromComponentInNewPrefab(popupPrefab)
                .UnderTransformGroup("Popups");
            Container.Bind<BaseScreen>().FromComponentsInHierarchy(null, true).AsCached();
            Container.Bind<IScreenManager>().To<BaseScreenManager>().AsSingle();
        }

        private void BindRun()
        {
            Container.Bind<ScoreCounter>().AsSingle();
            Container.BindInterfacesAndSelfTo<RunSession>().AsSingle();
            Container.Bind<PlayerProgress>().AsSingle();
            Container.BindInterfacesAndSelfTo<PlayerSettings>().AsSingle();
            Container.BindInterfacesAndSelfTo<RunReferee>().AsSingle();
            Container.Bind<RunPresenter>().AsSingle();
            Container.BindInterfacesAndSelfTo<GameFlow>().AsSingle();
            Container.BindInterfacesAndSelfTo<RunLoop>().AsSingle();
        }

        [Serializable]
        private struct FxPrefab
        {
            public FxId Id;
            public PooledParticleFxView Prefab;
            public int PoolSize;
        }
    }
}
