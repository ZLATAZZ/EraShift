using UnityEngine;
using VVK.Gameplay.Audio;
using Zenject;

namespace VVK.Installers
{
    public sealed class AudioInstaller : MonoInstaller
    {
        [Header("Config")]
        [SerializeField] private GameAudioConfig _audioConfig;

        [Header("Scene References")]
        [SerializeField] private GameAudioPlayer _audioPlayer;

        public override void InstallBindings()
        {
            Container.BindInstance(_audioConfig)
                .AsSingle();

            Container.Bind<IGameAudioPlayer>()
                .FromInstance(_audioPlayer)
                .AsSingle();
        }
    }
}