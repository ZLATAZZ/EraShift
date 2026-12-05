namespace VVK.Gameplay.Levels
{
    public interface ILevelSessionService
    {
        int SelectedLevelIndex { get; }

        void SetSelectedLevel(int levelIndex);
    }
}