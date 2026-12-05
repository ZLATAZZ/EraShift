using System;
using UnityEngine;

namespace VVK.Gameplay.Pause
{
    public sealed class GamePauseService : IGamePauseService, IDisposable
    {
        private float _previousTimeScale = 1f;

        public bool IsPaused { get; private set; }

        public event Action<bool> Changed;

        public void Pause()
        {
            if (IsPaused)
            {
                return;
            }

            _previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;

            IsPaused = true;
            Changed?.Invoke(true);
        }

        public void Resume()
        {
            if (!IsPaused)
            {
                return;
            }

            Time.timeScale = Mathf.Approximately(_previousTimeScale, 0f)
                ? 1f
                : _previousTimeScale;

            IsPaused = false;
            Changed?.Invoke(false);
        }

        public void Toggle()
        {
            if (IsPaused)
            {
                Resume();
                return;
            }

            Pause();
        }

        public void Dispose()
        {
            Time.timeScale = 1f;
        }
    }
}