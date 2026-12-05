using UnityEngine;
using VVK.Gameplay.Corpse;
using Zenject;

namespace VVK.Installers
{
    public sealed class CorpseInstaller : MonoInstaller
    {
        [Header("Corpse Story")]
        [SerializeField] private CorpseStoryConfig _corpseStoryConfig;

        public override void InstallBindings()
        {
            Container.BindInstance(_corpseStoryConfig)
                .AsSingle();
        }
    }
}