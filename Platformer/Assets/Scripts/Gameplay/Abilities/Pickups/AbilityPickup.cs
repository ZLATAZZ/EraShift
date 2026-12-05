using UnityEngine;
using VVK.Gameplay.Audio;
using VVK.Gameplay.Levels;
using VVK.Gameplay.Player;
using Zenject;

namespace VVK.Gameplay.Abilities.Pickups
{
    [RequireComponent(typeof(Collider))]
    public sealed class AbilityPickup : MonoBehaviour
    {
        private enum PickupMode
        {
            Ability = 0,
            GameCompletion = 1
        }

        [Header("References")]
        [SerializeField] private Transform _interactionPoint;
        [SerializeField] private GameObject _visualRoot;

        private IPlayerAbilityWriter _abilityWriter;
        private PlayerPickupInteractionController _interactionController;
        private IGameAudioPlayer _audioPlayer;
        private LevelFlowController _levelFlowController;

        private PlayerAbilityType _abilityType;
        private PickupMode _mode = PickupMode.Ability;
        private bool _isInitialized;
        private bool _isPickedUp;

        public Transform InteractionPoint => _interactionPoint != null
            ? _interactionPoint
            : transform;

        [Inject]
        public void Construct(
            IPlayerAbilityWriter abilityWriter,
            PlayerPickupInteractionController interactionController,
            IGameAudioPlayer audioPlayer,
            LevelFlowController levelFlowController)
        {
            _abilityWriter = abilityWriter;
            _interactionController = interactionController;
            _audioPlayer = audioPlayer;
            _levelFlowController = levelFlowController;
        }

        public void Initialize(PlayerAbilityType abilityType)
        {
            _abilityType = abilityType;
            _mode = PickupMode.Ability;
            _isInitialized = true;
        }

        public void InitializeGameCompletion()
        {
            _mode = PickupMode.GameCompletion;
            _isInitialized = true;
        }

        private void Reset()
        {
            if (TryGetComponent(out Collider pickupCollider))
            {
                pickupCollider.isTrigger = true;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_isPickedUp || !_isInitialized)
            {
                return;
            }

            if (!other.TryGetComponent(out PlayerTriggerTarget playerTarget))
            {
                return;
            }

            if (playerTarget.MovementMotor == null)
            {
                return;
            }

            _interactionController.PlayPickupSequence(this);
        }

        public void Collect()
        {
            if (_isPickedUp)
            {
                return;
            }

            _isPickedUp = true;

            if (_mode == PickupMode.Ability)
            {
                CollectAbility();
                return;
            }

            CompleteGame();
        }

        private void CollectAbility()
        {
            _abilityWriter.Unlock(_abilityType);
            _audioPlayer?.PlayAt(GameAudioId.AbilityPickup, transform.position);
            HideVisual();
        }

        private void CompleteGame()
        {
            _audioPlayer?.PlayAt(GameAudioId.AbilityPickup, transform.position);
            HideVisual();
            _levelFlowController.CompleteGameAndReturnToMainMenu();
        }

        private void HideVisual()
        {
            if (_visualRoot != null)
            {
                _visualRoot.SetActive(false);
                return;
            }

            gameObject.SetActive(false);
        }
    }
}