using System;

namespace VVK.Core.Settings
{
    [Serializable]
    public sealed class GameSettingsData
    {
        public float MouseSensitivity = 0.12f;
        public float CameraFov = 60f;
        public float MusicVolume = 0.8f;
        public float SfxVolume = 0.8f;
    }
}