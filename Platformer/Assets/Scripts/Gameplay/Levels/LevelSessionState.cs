using UnityEngine;

namespace VVK.Gameplay.Levels
{
    [CreateAssetMenu(
        fileName = "LevelSessionState",
        menuName = "VVK/Gameplay/Levels/Level Session State")]
    public sealed class LevelSessionState : ScriptableObject, ILevelSessionService
    {
        [SerializeField, Min(0)] private int _defaultSelectedLevelIndex;

        private int _selectedLevelIndex;
        private bool _isInitialized;

        public int SelectedLevelIndex
        {
            get
            {
                EnsureInitialized();
                return _selectedLevelIndex;
            }
        }

        public void SetSelectedLevel(int levelIndex)
        {
            _selectedLevelIndex = Mathf.Max(0, levelIndex);
            _isInitialized = true;
        }

        private void EnsureInitialized()
        {
            if (_isInitialized)
            {
                return;
            }

            _selectedLevelIndex = Mathf.Max(0, _defaultSelectedLevelIndex);
            _isInitialized = true;
        }
    }
}