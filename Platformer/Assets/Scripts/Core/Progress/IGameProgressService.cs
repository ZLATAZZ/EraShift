namespace VVK.Core.Progress
{
    public interface IGameProgressService
    {
        int HighestUnlockedLevelIndex { get; }

        bool IsLevelUnlocked(int levelIndex);
        void CompleteLevel(int levelIndex);
        void ResetProgress();
        void Save();
    }
}