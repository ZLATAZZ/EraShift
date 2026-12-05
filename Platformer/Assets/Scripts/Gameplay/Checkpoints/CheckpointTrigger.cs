using UnityEngine;
using VVK.Gameplay.Audio;
using VVK.Gameplay.Player;
using Zenject;

namespace VVK.Gameplay.Checkpoints
{
    [RequireComponent(typeof(Collider))]
    public sealed class CheckpointTrigger : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private SpawnPointMarker _spawnPoint;

        [Header("Settings")]
        [SerializeField] private bool _disableAfterActivation = true;

        private IGameAudioPlayer _audioPlayer;
        private bool _isActivated;

        [Inject]
        public void Construct(IGameAudioPlayer audioPlayer)
        {
            _audioPlayer = audioPlayer;
        }

        private void Reset()
        {
            if (TryGetComponent(out Collider triggerCollider))
            {
                triggerCollider.isTrigger = true;
            }
        }

        private void Awake()
        {
            if (_spawnPoint == null)
            {
                Debug.LogError($"{nameof(CheckpointTrigger)} is missing spawn point.", this);
                enabled = false;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_isActivated)
            {
                return;
            }

            if (!other.TryGetComponent(out PlayerTriggerTarget playerTarget))
            {
                return;
            }

            PlayerRespawnController respawnController = playerTarget.RespawnController;

            if (respawnController == null)
            {
                return;
            }

            respawnController.SetSpawnPoint(_spawnPoint.transform);

            _audioPlayer?.PlayAt(GameAudioId.Checkpoint, _spawnPoint.transform.position);

            _isActivated = true;

            if (_disableAfterActivation)
            {
                gameObject.SetActive(false);
            }
        }
    }
}