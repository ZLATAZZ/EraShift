using UnityEngine;
using VVK.Gameplay.Checkpoints;

namespace VVK.Gameplay.Player
{
    public sealed class PlayerTriggerTarget : MonoBehaviour
    {
        [Header("Player References")]
        [SerializeField] private PlayerMovementMotor _movementMotor;
        [SerializeField] private PlayerRespawnController _respawnController;

        public PlayerMovementMotor MovementMotor => _movementMotor;
        public PlayerRespawnController RespawnController => _respawnController;

        private void Awake()
        {
            if (_movementMotor == null)
            {
                Debug.LogError($"{nameof(PlayerTriggerTarget)} is missing {nameof(PlayerMovementMotor)}.", this);
                enabled = false;
                return;
            }

            if (_respawnController == null)
            {
                Debug.LogError($"{nameof(PlayerTriggerTarget)} is missing {nameof(PlayerRespawnController)}.", this);
                enabled = false;
            }
        }
    }
}