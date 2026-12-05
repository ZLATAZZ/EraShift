using System.Collections.Generic;
using UnityEngine;

namespace VVK.Gameplay.Levels
{
    [CreateAssetMenu(
        fileName = "LevelCatalog",
        menuName = "VVK/Gameplay/Levels/Level Catalog")]
    public sealed class LevelCatalog : ScriptableObject
    {
        [SerializeField] private string _mainGameSceneName = "MainGame";
        [SerializeField] private string _mainMenuSceneName = "MainMenu";

        [SerializeField] private List<LevelDefinition> _levels = new();

        public string MainGameSceneName => _mainGameSceneName;
        public string MainMenuSceneName => _mainMenuSceneName;
        public int Count => _levels.Count;

        public bool IsValidIndex(int levelIndex)
        {
            return levelIndex >= 0 && levelIndex < _levels.Count;
        }

        public bool TryGetLevel(int levelIndex, out LevelDefinition levelDefinition)
        {
            if (!IsValidIndex(levelIndex))
            {
                levelDefinition = null;
                return false;
            }

            levelDefinition = _levels[levelIndex];
            return levelDefinition != null;
        }

        public LevelDefinition GetLevel(int levelIndex)
        {
            if (!TryGetLevel(levelIndex, out LevelDefinition levelDefinition))
            {
                throw new System.ArgumentOutOfRangeException(
                    nameof(levelIndex),
                    levelIndex,
                    "Level index is outside of the level catalog range.");
            }

            return levelDefinition;
        }
    }
}