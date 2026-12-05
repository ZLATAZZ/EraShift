using UnityEngine;
using VVK.Gameplay.Checkpoints;
using VVK.Gameplay.Player;
using Zenject;

namespace VVK.Gameplay.Levels
{
    public sealed class LevelPlayerPlacementService : MonoBehaviour
    {
        private Transform _playerTransform;
        private PlayerMovementMotor _movementMotor;
        private PlayerRespawnController _respawnController;

        [Inject]
        public void Construct(
            PlayerMovementMotor movementMotor,
            PlayerRespawnController respawnController)
        {
            _movementMotor = movementMotor;
            _respawnController = respawnController;
            _playerTransform = movementMotor.transform;
        }

        public void PlacePlayerAt(Transform spawnPoint)
        {
            if (spawnPoint == null)
            {
                Debug.LogError("Cannot place player because spawn point is null.", this);
                return;
            }

            _movementMotor.ResetMotion();

            bool wasControllerEnabled =
                _movementMotor.Controller != null &&
                _movementMotor.Controller.enabled;

            if (wasControllerEnabled)
            {
                _movementMotor.Controller.enabled = false;
            }

            _playerTransform.SetPositionAndRotation(
                spawnPoint.position,
                spawnPoint.rotation);

            if (wasControllerEnabled)
            {
                _movementMotor.Controller.enabled = true;
            }

            _respawnController.SetSpawnPoint(spawnPoint);
        }
    }
}