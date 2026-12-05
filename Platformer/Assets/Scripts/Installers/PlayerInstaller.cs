using UnityEngine;
using VVK.Gameplay.Abilities;
using VVK.Gameplay.Input;
using VVK.Gameplay.Player;
using VVK.Gameplay.Checkpoints;
using Zenject;

namespace VVK.Installers
{
    public sealed class PlayerInstaller : MonoInstaller
    {
        [Header("Settings")]
        [SerializeField] private FirstPersonMovementSettings _movementSettings;

        [Header("Player Components")]
        [SerializeField] private PlayerMovementMotor _movementMotor;
        [SerializeField] private PlayerRespawnController _respawnController;
        [SerializeField] private PlayerPickupInteractionController _pickupInteractionController;

        public override void InstallBindings()
        {
            BindSettings();
            BindInput();
            BindAbilities();
            BindPlayerComponents();
            BindInteraction();
            BindControlLocking();
        }

        private void BindSettings()
        {
            Container.BindInstance(_movementSettings)
                .AsSingle();
        }

        private void BindInput()
        {
            Container.BindInterfacesAndSelfTo<GameInputReader>()
                .AsSingle();
        }

        private void BindAbilities()
        {
            Container.BindInterfacesAndSelfTo<PlayerAbilityService>()
                .AsSingle();
        }

        private void BindPlayerComponents()
        {
            Container.Bind<PlayerMovementMotor>()
                .FromInstance(_movementMotor)
                .AsSingle();

            Container.Bind<PlayerRespawnController>()
                .FromInstance(_respawnController)
                .AsSingle();
        }

        private void BindInteraction()
        {
            Container.Bind<PlayerPickupInteractionController>()
                .FromInstance(_pickupInteractionController)
                .AsSingle();
        }

        private void BindControlLocking()
        {
            Container.Bind<IPlayerControlLockService>()
                .To<PlayerControlLockService>()
                .AsSingle();
        }
    }
}