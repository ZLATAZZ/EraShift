using System;

namespace VVK.Core.Settings
{
    public interface IGameSettingsReader
    {
        float MouseSensitivity { get; }
        float CameraFov { get; }
        float MusicVolume { get; }
        float SfxVolume { get; }

        event Action Changed;
    }
}