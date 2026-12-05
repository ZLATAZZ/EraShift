using UnityEngine;
using VVK.Gameplay.Input;
using Zenject;

namespace VVK.Gameplay.Pause
{
    public sealed class GamePauseInputHandler : MonoBehaviour
    {
        private IPlayerInputReader _inputReader;
        private IGamePauseService _pauseService;
        private IGamePauseBlocker _pauseBlocker;

        [Inject]
        public void Construct(
            IPlayerInputReader inputReader,
            IGamePauseService pauseService,
            IGamePauseBlocker pauseBlocker)
        {
            _inputReader = inputReader;
            _pauseService = pauseService;
            _pauseBlocker = pauseBlocker;
        }

        private void Update()
        {
            PlayerInputState input = _inputReader.Read();

            if (!input.PausePressed)
            {
                return;
            }

            if (!_pauseService.IsPaused && _pauseBlocker.IsBlocked)
            {
                return;
            }

            _pauseService.Toggle();
        }
    }
}