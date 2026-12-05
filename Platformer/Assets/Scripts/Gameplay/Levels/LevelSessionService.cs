namespace VVK.Gameplay.Levels
{
    public sealed class LevelSessionService : ILevelSessionService
    {
        public int SelectedLevelIndex { get; private set; }

        public void SetSelectedLevel(int levelIndex)
        {
            SelectedLevelIndex = levelIndex;
        }
    }
}