using UnityEngine;
using VVK.Core.Progress;
using VVK.Core.SceneManagement;
using VVK.Core.Settings;
using VVK.Gameplay.Levels;
using Zenject;

namespace VVK.Installers
{
    public sealed class MainMenuInstaller : MonoInstaller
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
    }
}