using UnityEngine;
using UnityEngine.Audio;
using VVK.Core.Settings;
using Zenject;

namespace VVK.Gameplay.Audio
{
    public sealed class AudioMixerVolumeController : MonoBehaviour
    {
        private const float MinDecibels = -80f;
        private const float MaxDecibels = 0f;

        [Header("Mixer")]
        [SerializeField] private AudioMixer _audioMixer;

        [Header("Exposed Parameters")]
        [SerializeField] private string _musicVolumeParameter = "MusicVolume";
        [SerializeField] private string _sfxVolumeParameter = "SfxVolume";

        private IGameSettingsReader _settingsReader;
        private bool _isSubscribed;

        [Inject]
        public void Construct(IGameSettingsReader settingsReader)
        {
            _settingsReader = settingsReader;
            Subscribe();
            ApplyVolumes();
        }

        private void Awake()
        {
            if (_audioMixer == null)
            {
                Debug.LogError($"{nameof(AudioMixerVolumeController)} is missing AudioMixer.", this);
                enabled = false;
            }
        }

        private void Start()
        {
            ApplyVolumes();
        }

        private void OnEnable()
        {
            Subscribe();
            ApplyVolumes();
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        private void OnDestroy()
        {
            Unsubscribe();
        }

        private void Subscribe()
        {
            if (_isSubscribed || _settingsReader == null)
            {
                return;
            }

            _settingsReader.Changed += ApplyVolumes;
            _isSubscribed = true;
        }

        private void Unsubscribe()
        {
            if (!_isSubscribed || _settingsReader == null)
            {
                return;
            }

            _settingsReader.Changed -= ApplyVolumes;
            _isSubscribed = false;
        }

        private void ApplyVolumes()
        {
            if (_audioMixer == null || _settingsReader == null)
            {
                return;
            }

            SetVolume(_musicVolumeParameter, _settingsReader.MusicVolume);
            SetVolume(_sfxVolumeParameter, _settingsReader.SfxVolume);
        }

        private void SetVolume(string parameterName, float linearVolume)
        {
            if (string.IsNullOrWhiteSpace(parameterName))
            {
                Debug.LogWarning($"{nameof(AudioMixerVolumeController)} has empty mixer parameter name.", this);
                return;
            }

            float decibels = ConvertLinearVolumeToDecibels(linearVolume);
            bool wasApplied = _audioMixer.SetFloat(parameterName, decibels);

            if (!wasApplied)
            {
                Debug.LogWarning(
                    $"AudioMixer parameter '{parameterName}' was not found or is not exposed.",
                    this);
            }
        }

        private static float ConvertLinearVolumeToDecibels(float linearVolume)
        {
            if (linearVolume <= 0.0001f)
            {
                return MinDecibels;
            }

            float decibels = Mathf.Log10(linearVolume) * 20f;
            return Mathf.Clamp(decibels, MinDecibels, MaxDecibels);
        }
    }
}