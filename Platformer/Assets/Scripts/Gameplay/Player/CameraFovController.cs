using UnityEngine;
using VVK.Core.Settings;
using Zenject;

namespace VVK.Gameplay.Player
{
    public sealed class CameraFovController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera _camera;

        private IGameSettingsReader _settingsReader;

        [Inject]
        public void Construct(IGameSettingsReader settingsReader)
        {
            _settingsReader = settingsReader;
        }

        private void Awake()
        {
            if (_camera == null)
            {
                Debug.LogError($"{nameof(CameraFovController)} is missing camera reference.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            ApplyFov();

            if (_settingsReader != null)
            {
                _settingsReader.Changed += ApplyFov;
            }
        }

        private void OnDisable()
        {
            if (_settingsReader != null)
            {
                _settingsReader.Changed -= ApplyFov;
            }
        }

        private void ApplyFov()
        {
            if (_camera == null || _settingsReader == null)
            {
                return;
            }

            _camera.fieldOfView = _settingsReader.CameraFov;
        }
    }
}