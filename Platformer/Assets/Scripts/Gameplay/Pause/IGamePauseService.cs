using System;

namespace VVK.Gameplay.Pause
{
    public interface IGamePauseService
    {
        bool IsPaused { get; }

        event Action<bool> Changed;

        void Pause();
        void Resume();
        void Toggle();
    }
}