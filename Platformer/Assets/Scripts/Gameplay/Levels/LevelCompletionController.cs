using VVK.Core.Progress;

namespace VVK.Gameplay.Levels
{
    public sealed class LevelCompletionController
    {
        private readonly IGameProgressService _gameProgressService;
        private readonly ILevelSessionService _levelSessionService;

        public LevelCompletionController(
            IGameProgressService gameProgressService,
            ILevelSessionService levelSessionService)
        {
            _gameProgressService = gameProgressService;
            _levelSessionService = levelSessionService;
        }

        public void CompleteCurrentLevel()
        {
            _gameProgressService.CompleteLevel(_levelSessionService.SelectedLevelIndex);
        }
    }
}