using System;
using UnityEngine;

namespace VVK.Core.Settings
{
    public sealed class GameSettingsService : IGameSettingsReader, IGameSettingsWriter
    {
        private readonly IGameSettingsStorage _storage;

        private GameSettingsData _data;

        public event Action Changed;

        public float MouseSensitivity => _data.MouseSensitivity;
        public float CameraFov => _data.CameraFov;
        public float MusicVolume => _data.MusicVolume;
        public float SfxVolume => _data.SfxVolume;

        public GameSettingsService(IGameSettingsStorage storage)
        {
            _storage = storage;
            _data = Sanitize(_storage.Load());
            _storage.Save(_data);
        }

        public void SetMouseSensitivity(float value)
        {
            SetValue(
                Mathf.Clamp(
                    value,
                    GameSettingsLimits.MinMouseSensitivity,
                    GameSettingsLimits.MaxMouseSensitivity),
                _data.MouseSensitivity,
                newValue => _data.MouseSensitivity = newValue);
        }

        public void SetCameraFov(float value)
        {
            SetValue(
                Mathf.Clamp(
                    value,
                    GameSettingsLimits.MinCameraFov,
                    GameSettingsLimits.MaxCameraFov),
                _data.CameraFov,
                newValue => _data.CameraFov = newValue);
        }

        public void SetMusicVolume(float value)
        {
            SetValue(
                Mathf.Clamp01(value),
                _data.MusicVolume,
                newValue => _data.MusicVolume = newValue);
        }

        public void SetSfxVolume(float value)
        {
            SetValue(
                Mathf.Clamp01(value),
                _data.SfxVolume,
                newValue => _data.SfxVolume = newValue);
        }

        public void ResetToDefaults()
        {
            _data = Sanitize(new GameSettingsData());
            _storage.Save(_data);
            Changed?.Invoke();
        }

        private void SetValue(float newValue, float oldValue, Action<float> apply)
        {
            if (Mathf.Approximately(newValue, oldValue))
            {
                return;
            }

            apply.Invoke(newValue);
            _storage.Save(_data);
            Changed?.Invoke();
        }

        private static GameSettingsData Sanitize(GameSettingsData data)
        {
            if (data == null)
            {
                data = new GameSettingsData();
            }

            data.MouseSensitivity = Mathf.Clamp(
                data.MouseSensitivity,
                GameSettingsLimits.MinMouseSensitivity,
                GameSettingsLimits.MaxMouseSensitivity);

            data.CameraFov = Mathf.Clamp(
                data.CameraFov,
                GameSettingsLimits.MinCameraFov,
                GameSettingsLimits.MaxCameraFov);

            data.MusicVolume = Mathf.Clamp01(data.MusicVolume);
            data.SfxVolume = Mathf.Clamp01(data.SfxVolume);

            return data;
        }
    }
}