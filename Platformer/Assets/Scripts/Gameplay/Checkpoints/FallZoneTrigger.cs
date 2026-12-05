using UnityEngine;
using VVK.Gameplay.Audio;
using VVK.Gameplay.Player;
using Zenject;

namespace VVK.Gameplay.Checkpoints
{
    [RequireComponent(typeof(Collider))]
    public sealed class FallZoneTrigger : MonoBehaviour
    {
        private IGameAudioPlayer _audioPlayer;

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

        private void OnTriggerEnter(Collider other)
        {
            if (!other.TryGetComponent(out PlayerTriggerTarget playerTarget))
            {
                return;
            }

            PlayerRespawnController respawnController = playerTarget.RespawnController;

            if (respawnController == null)
            {
                Debug.LogWarning("Player entered fall zone, but respawn controller is missing.", this);
                return;
            }

            _audioPlayer?.PlayAt(GameAudioId.PlayerDeath, playerTarget.transform.position);

            respawnController.Respawn();
        }
    }
}