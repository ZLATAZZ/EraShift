using UnityEngine;
using VVK.Core.Settings;
using VVK.Gameplay.Input;
using Zenject;

namespace VVK.Gameplay.Player
{
    public sealed class PlayerLook : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform _cameraRoot;

        private IPlayerInputReader _inputReader;
        private IPlayerControlLockService _controlLockService;
        private IGameSettingsReader _settingsReader;
        private FirstPersonMovementSettings _movementSettings;

        private float _pitch;

        [Inject]
        public void Construct(
            IPlayerInputReader inputReader,
            IPlayerControlLockService controlLockService,
            IGameSettingsReader settingsReader,
            FirstPersonMovementSettings movementSettings)
        {
            _inputReader = inputReader;
            _controlLockService = controlLockService;
            _settingsReader = settingsReader;
            _movementSettings = movementSettings;
        }

        private void Awake()
        {
            if (_cameraRoot == null)
            {
                Debug.LogError($"{nameof(PlayerLook)} is missing camera root.", this);
                enabled = false;
            }
        }

        private void Update()
        {
            if (_controlLockService.IsLocked)
            {
                return;
            }

            PlayerInputState input = _inputReader.Read();
            Vector2 look = input.Look * _settingsReader.MouseSensitivity;

            _pitch -= look.y;
            _pitch = Mathf.Clamp(
                _pitch,
                -_movementSettings.MaxPitch,
                _movementSettings.MaxPitch);

            transform.Rotate(Vector3.up * look.x);
            _cameraRoot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }
    }
}