using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VVK.Core.Settings;
using Zenject;

namespace VVK.UI.Settings
{
    public sealed class SettingsPanelView : MonoBehaviour
    {
        [Header("Sliders")]
        [SerializeField] private Slider _sensitivitySlider;
        [SerializeField] private Slider _fovSlider;
        [SerializeField] private Slider _musicVolumeSlider;
        [SerializeField] private Slider _sfxVolumeSlider;

        [Header("Value Labels")]
        [SerializeField] private TMP_Text _sensitivityValueText;
        [SerializeField] private TMP_Text _fovValueText;
        [SerializeField] private TMP_Text _musicVolumeValueText;
        [SerializeField] private TMP_Text _sfxVolumeValueText;

        [Header("Buttons")]
        [SerializeField] private Button _resetButton;

        private IGameSettingsReader _settingsReader;
        private IGameSettingsWriter _settingsWriter;

        private bool _isRefreshing;

        [Inject]
        public void Construct(
            IGameSettingsReader settingsReader,
            IGameSettingsWriter settingsWriter)
        {
            _settingsReader = settingsReader;
            _settingsWriter = settingsWriter;
        }

        private void Awake()
        {
            ConfigureSliders();
            AddListeners();
        }

        private void OnEnable()
        {
            Refresh();

            if (_settingsReader != null)
            {
                _settingsReader.Changed += Refresh;
            }
        }

        private void OnDisable()
        {
            if (_settingsReader != null)
            {
                _settingsReader.Changed -= Refresh;
            }
        }

        private void OnDestroy()
        {
            RemoveListeners();
        }

        private void ConfigureSliders()
        {
            ConfigureSlider(
                _sensitivitySlider,
                GameSettingsLimits.MinMouseSensitivity,
                GameSettingsLimits.MaxMouseSensitivity);

            ConfigureSlider(
                _fovSlider,
                GameSettingsLimits.MinCameraFov,
                GameSettingsLimits.MaxCameraFov);

            ConfigureSlider(
                _musicVolumeSlider,
                GameSettingsLimits.MinVolume,
                GameSettingsLimits.MaxVolume);

            ConfigureSlider(
                _sfxVolumeSlider,
                GameSettingsLimits.MinVolume,
                GameSettingsLimits.MaxVolume);
        }

        private static void ConfigureSlider(Slider slider, float minValue, float maxValue)
        {
            if (slider == null)
            {
                return;
            }

            slider.minValue = minValue;
            slider.maxValue = maxValue;
            slider.wholeNumbers = false;
        }

        private void AddListeners()
        {
            if (_sensitivitySlider != null)
            {
                _sensitivitySlider.onValueChanged.AddListener(OnSensitivityChanged);
            }

            if (_fovSlider != null)
            {
                _fovSlider.onValueChanged.AddListener(OnFovChanged);
            }

            if (_musicVolumeSlider != null)
            {
                _musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
            }

            if (_sfxVolumeSlider != null)
            {
                _sfxVolumeSlider.onValueChanged.AddListener(OnSfxVolumeChanged);
            }

            if (_resetButton != null)
            {
                _resetButton.onClick.AddListener(OnResetClicked);
            }
        }

        private void RemoveListeners()
        {
            if (_sensitivitySlider != null)
            {
                _sensitivitySlider.onValueChanged.RemoveListener(OnSensitivityChanged);
            }

            if (_fovSlider != null)
            {
                _fovSlider.onValueChanged.RemoveListener(OnFovChanged);
            }

            if (_musicVolumeSlider != null)
            {
                _musicVolumeSlider.onValueChanged.RemoveListener(OnMusicVolumeChanged);
            }

            if (_sfxVolumeSlider != null)
            {
                _sfxVolumeSlider.onValueChanged.RemoveListener(OnSfxVolumeChanged);
            }

            if (_resetButton != null)
            {
                _resetButton.onClick.RemoveListener(OnResetClicked);
            }
        }

        private void Refresh()
        {
            if (_settingsReader == null)
            {
                return;
            }

            _isRefreshing = true;

            SetSliderValue(_sensitivitySlider, _settingsReader.MouseSensitivity);
            SetSliderValue(_fovSlider, _settingsReader.CameraFov);
            SetSliderValue(_musicVolumeSlider, _settingsReader.MusicVolume);
            SetSliderValue(_sfxVolumeSlider, _settingsReader.SfxVolume);

            RefreshLabels();

            _isRefreshing = false;
        }

        private static void SetSliderValue(Slider slider, float value)
        {
            if (slider != null)
            {
                slider.SetValueWithoutNotify(value);
            }
        }

        private void RefreshLabels()
        {
            if (_settingsReader == null)
            {
                return;
            }

            SetText(_sensitivityValueText, _settingsReader.MouseSensitivity.ToString("0.00"));
            SetText(_fovValueText, $"{_settingsReader.CameraFov:0}");
            SetText(_musicVolumeValueText, $"{_settingsReader.MusicVolume * 100f:0}%");
            SetText(_sfxVolumeValueText, $"{_settingsReader.SfxVolume * 100f:0}%");
        }

        private static void SetText(TMP_Text text, string value)
        {
            if (text != null)
            {
                text.text = value;
            }
        }

        private void OnSensitivityChanged(float value)
        {
            if (_isRefreshing)
            {
                return;
            }

            _settingsWriter.SetMouseSensitivity(value);
            RefreshLabels();
        }

        private void OnFovChanged(float value)
        {
            if (_isRefreshing)
            {
                return;
            }

            _settingsWriter.SetCameraFov(value);
            RefreshLabels();
        }

        private void OnMusicVolumeChanged(float value)
        {
            if (_isRefreshing)
            {
                return;
            }

            _settingsWriter.SetMusicVolume(value);
            RefreshLabels();
        }

        private void OnSfxVolumeChanged(float value)
        {
            if (_isRefreshing)
            {
                return;
            }

            _settingsWriter.SetSfxVolume(value);
            RefreshLabels();
        }

        private void OnResetClicked()
        {
            _settingsWriter.ResetToDefaults();
        }
    }
}