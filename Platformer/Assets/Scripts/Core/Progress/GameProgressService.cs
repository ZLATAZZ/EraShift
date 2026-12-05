using UnityEngine;
using VVK.Gameplay.Levels;

namespace VVK.Core.Progress
{
    public sealed class GameProgressService : IGameProgressService
    {
        private readonly IGameProgressStorage _storage;
        private readonly LevelCatalog _levelCatalog;

        private GameProgressData _data;

        public int HighestUnlockedLevelIndex => _data.HighestUnlockedLevelIndex;

        public GameProgressService(
            IGameProgressStorage storage,
            LevelCatalog levelCatalog)
        {
            _storage = storage;
            _levelCatalog = levelCatalog;
            _data = Sanitize(_storage.Load());
        }

        public bool IsLevelUnlocked(int levelIndex)
        {
            if (!_levelCatalog.IsValidIndex(levelIndex))
            {
                return false;
            }

            return levelIndex <= _data.HighestUnlockedLevelIndex;
        }

        public void CompleteLevel(int levelIndex)
        {
            if (!_levelCatalog.IsValidIndex(levelIndex))
            {
                return;
            }

            int nextUnlockedLevelIndex = Mathf.Clamp(
                levelIndex + 1,
                0,
                _levelCatalog.Count - 1);

            if (nextUnlockedLevelIndex <= _data.HighestUnlockedLevelIndex)
            {
                return;
            }

            _data.HighestUnlockedLevelIndex = nextUnlockedLevelIndex;
            _storage.Save(_data);
        }

        public void ResetProgress()
        {
            _data = CreateDefault();
            _storage.Save(_data);
        }

        public void Save()
        {
            _storage.Save(_data);
        }

        private GameProgressData Sanitize(GameProgressData data)
        {
            if (data == null)
            {
                return CreateDefault();
            }

            data.HighestUnlockedLevelIndex = Mathf.Clamp(
                data.HighestUnlockedLevelIndex,
                0,
                Mathf.Max(0, _levelCatalog.Count - 1));

            return data;
        }

        private static GameProgressData CreateDefault()
        {
            return new GameProgressData
            {
                HighestUnlockedLevelIndex = 0
            };
        }
    }
}