using UnityEngine;
using UnityEngine.UI;
using VVK.Core.Progress;
using VVK.Core.SceneManagement;
using VVK.Gameplay.Levels;
using Zenject;

namespace VVK.UI.MainMenu
{
    public sealed class LevelSelectController : MonoBehaviour
    {
        [Header("Navigation")]
        [SerializeField] private Button _nextButton;
        [SerializeField] private Button _previousButton;
        [SerializeField] private SwipeController _swipeController;

        [Header("State")]
        [SerializeField] private Button _playButton;
        [SerializeField] private GameObject _lockedView;

        [Header("Pages")]
        [SerializeField] private LevelPageView[] _pages = new LevelPageView[0];

        private IGameProgressService _gameProgressService;
        private ISceneLoader _sceneLoader;
        private LevelCatalog _levelCatalog;
        private ILevelSessionService _levelSessionService;

        private int _currentLevelIndex;

        [Inject]
        public void Construct(
            IGameProgressService gameProgressService,
            ISceneLoader sceneLoader,
            LevelCatalog levelCatalog,
            ILevelSessionService levelSessionService)
        {
            _gameProgressService = gameProgressService;
            _sceneLoader = sceneLoader;
            _levelCatalog = levelCatalog;
            _levelSessionService = levelSessionService;
        }

        private void Awake()
        {
            ValidateReferences();

            _nextButton.onClick.AddListener(OnNextClicked);
            _previousButton.onClick.AddListener(OnPreviousClicked);
            _playButton.onClick.AddListener(OnPlayClicked);
        }

        private void OnDestroy()
        {
            if (_nextButton != null)
            {
                _nextButton.onClick.RemoveListener(OnNextClicked);
            }

            if (_previousButton != null)
            {
                _previousButton.onClick.RemoveListener(OnPreviousClicked);
            }

            if (_playButton != null)
            {
                _playButton.onClick.RemoveListener(OnPlayClicked);
            }
        }

        public void Show()
        {
            if (_levelCatalog.Count <= 0)
            {
                SetEmptyState();
                return;
            }

            RebuildPages();

            _currentLevelIndex = Mathf.Clamp(
                _gameProgressService.HighestUnlockedLevelIndex,
                0,
                _levelCatalog.Count - 1);

            _swipeController.ConfigurePageCount(_levelCatalog.Count);
            _swipeController.SetPage(_currentLevelIndex);

            RefreshState();
        }

        private void RebuildPages()
        {
            int count = Mathf.Min(_pages.Length, _levelCatalog.Count);

            for (int i = 0; i < count; i++)
            {
                if (_pages[i] == null)
                {
                    continue;
                }

                LevelDefinition levelDefinition = _levelCatalog.GetLevel(i);
                bool isUnlocked = _gameProgressService.IsLevelUnlocked(i);

                Sprite spriteToShow = isUnlocked
                    ? levelDefinition.PreviewSprite
                    : levelDefinition.LockedPreviewSprite;

                _pages[i].Bind(spriteToShow);
            }

            for (int i = count; i < _pages.Length; i++)
            {
                if (_pages[i] != null)
                {
                    _pages[i].Hide();
                }
            }
        }

        private void OnNextClicked()
        {
            if (_currentLevelIndex >= _levelCatalog.Count - 1)
            {
                return;
            }

            _currentLevelIndex++;
            _swipeController.Next();
            RefreshState();
        }

        private void OnPreviousClicked()
        {
            if (_currentLevelIndex <= 0)
            {
                return;
            }

            _currentLevelIndex--;
            _swipeController.Previous();
            RefreshState();
        }

        private void OnPlayClicked()
        {
            if (!_gameProgressService.IsLevelUnlocked(_currentLevelIndex))
            {
                return;
            }

            _levelSessionService.SetSelectedLevel(_currentLevelIndex);
            _sceneLoader.LoadScene(_levelCatalog.MainGameSceneName);
        }

        private void RefreshState()
        {
            bool isUnlocked = _gameProgressService.IsLevelUnlocked(_currentLevelIndex);

            _playButton.gameObject.SetActive(isUnlocked);

            if (_lockedView != null)
            {
                _lockedView.SetActive(!isUnlocked);
            }

            _previousButton.interactable = _currentLevelIndex > 0;
            _nextButton.interactable = _currentLevelIndex < _levelCatalog.Count - 1;
        }

        private void SetEmptyState()
        {
            _playButton.gameObject.SetActive(false);
            _previousButton.interactable = false;
            _nextButton.interactable = false;

            if (_lockedView != null)
            {
                _lockedView.SetActive(false);
            }
        }

        private void ValidateReferences()
        {
            if (_nextButton == null ||
                _previousButton == null ||
                _playButton == null ||
                _swipeController == null)
            {
                Debug.LogError($"{nameof(LevelSelectController)} is not fully configured.", this);
                enabled = false;
            }
        }
    }
}