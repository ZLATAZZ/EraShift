namespace VVK.Core.Settings
{
    public interface IGameSettingsWriter
    {
        void SetMouseSensitivity(float value);
        void SetCameraFov(float value);
        void SetMusicVolume(float value);
        void SetSfxVolume(float value);
        void ResetToDefaults();
    }
}