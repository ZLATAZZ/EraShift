using UnityEngine;
using VVK.Core.Progress;
using VVK.Core.SceneManagement;
using VVK.Core.Settings;
using VVK.Gameplay.Corpse;
using VVK.Gameplay.Levels;
using VVK.Gameplay.Pause;
using VVK.UI.Pause;
using Zenject;

namespace VVK.Installers
{
    public sealed class MainGameInstaller : MonoInstaller
    {
        [Header("Configs")]
        [SerializeField] private LevelCatalog _levelCatalog;
        [SerializeField] private LevelSessionState _levelSessionState;

        public override void InstallBindings()
        {
            BindConfigs();
            BindProgress();
            BindSettings();
            BindSceneManagement();
            BindLevelServices();
            BindSceneComponents();
            BindPause();
        }

        private void BindConfigs()
        {
            Container.Bind<LevelCatalog>()
                .FromInstance(_levelCatalog)
                .AsSingle();

            Container.Bind<LevelSessionState>()
                .FromInstance(_levelSessionState)
                .AsSingle();

            Container.Bind<ILevelSessionService>()
                .FromInstance(_levelSessionState)
                .AsSingle();
        }

        private void BindProgress()
        {
            Container.Bind<IGameProgressStorage>()
                .To<JsonGameProgressStorage>()
                .AsSingle();

            Container.Bind<IGameProgressService>()
                .To<GameProgressService>()
                .AsSingle();
        }

        private void BindSettings()
        {
            Container.Bind<IGameSettingsStorage>()
                .To<JsonGameSettingsStorage>()
                .AsSingle();

            Container.BindInterfacesTo<GameSettingsService>()
                .AsSingle();
        }

        private void BindSceneManagement()
        {
            Container.Bind<ISceneLoader>()
                .To<SceneLoader>()
                .AsSingle();
        }

        private void BindLevelServices()
        {
            Container.Bind<LevelCompletionController>()
                .AsSingle();
        }

        private void BindSceneComponents()
        {
            Container.Bind<LevelRuntimeLoader>()
                .FromComponentInHierarchy()
                .AsSingle();

            Container.Bind<LevelFlowController>()
                .FromComponentInHierarchy()
                .AsSingle();

            Container.Bind<LevelPlayerPlacementService>()
                .FromComponentInHierarchy()
                .AsSingle();

            Container.Bind<CorpseStorySpawner>()
                .FromComponentInHierarchy()
                .AsSingle();

            Container.Bind<GamePauseInputHandler>()
                .FromComponentInHierarchy()
                .AsSingle();

            Container.Bind<PauseMenuController>()
                .FromComponentInHierarchy()
                .AsSingle();
        }

        private void BindPause()
        {
            Container.Bind<IGamePauseService>()
                .To<GamePauseService>()
                .AsSingle();

            Container.Bind<IGamePauseBlocker>()
                .To<GamePauseBlocker>()
                .AsSingle();
        }
    }
}