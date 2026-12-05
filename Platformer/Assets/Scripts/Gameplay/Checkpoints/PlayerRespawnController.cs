using UnityEngine;
using VVK.Gameplay.Player;

namespace VVK.Gameplay.Checkpoints
{
    public sealed class PlayerRespawnController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CharacterController _characterController;
        [SerializeField] private PlayerMovementMotor _movementMotor;

        private Transform _currentSpawnPoint;
        private bool _isRespawning;

        public void SetSpawnPoint(Transform spawnPoint)
        {
            if (spawnPoint == null)
            {
                Debug.LogWarning("Cannot set spawn point because spawn point is null.", this);
                return;
            }

            _currentSpawnPoint = spawnPoint;
        }

        public void Respawn()
        {
            if (_isRespawning || _currentSpawnPoint == null)
            {
                return;
            }

            _isRespawning = true;

            _movementMotor?.ResetMotion();

            bool wasControllerEnabled =
                _characterController != null &&
                _characterController.enabled;

            if (wasControllerEnabled)
            {
                _characterController.enabled = false;
            }

            transform.SetPositionAndRotation(
                _currentSpawnPoint.position,
                Quaternion.Euler(0f, _currentSpawnPoint.eulerAngles.y, 0f));

            if (wasControllerEnabled)
            {
                _characterController.enabled = true;
            }

            _isRespawning = false;
        }
    }
}