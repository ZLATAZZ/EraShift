using UnityEngine;
using VVK.Core.Progress;
using VVK.Core.SceneManagement;
using VVK.Gameplay.Levels;
using Zenject;

namespace VVK.UI.MainMenu
{
    public sealed class MainMenuController : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private GameObject _mainMenuPanel;
        [SerializeField] private GameObject _levelSelectPanel;
        [SerializeField] private GameObject _settingsPanel;

        [Header("Controllers")]
        [SerializeField] private LevelSelectController _levelSelectController;

        private IGameProgressService _gameProgressService;
        private ISceneLoader _sceneLoader;
        private LevelCatalog _levelCatalog;
        private ILevelSessionService _levelSessionService;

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
        }

        private void Start()
        {
            ShowMainMenu();
        }

        public void OnNewGameClicked()
        {
            _gameProgressService.ResetProgress();
            _levelSessionService.SetSelectedLevel(0);
            _sceneLoader.LoadScene(_levelCatalog.MainGameSceneName);
        }

        public void OnLevelSelectClicked()
        {
            ShowLevelSelect();
            _levelSelectController.Show();
        }

        public void OnSettingsClicked()
        {
            ShowSettings();
        }

        public void OnBackClicked()
        {
            ShowMainMenu();
        }

        public void OnQuitClicked()
        {
            Application.Quit();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }

        private void ShowMainMenu()
        {
            _mainMenuPanel.SetActive(true);
            _levelSelectPanel.SetActive(false);

            if (_settingsPanel != null)
            {
                _settingsPanel.SetActive(false);
            }
        }

        private void ShowLevelSelect()
        {
            _mainMenuPanel.SetActive(false);
            _levelSelectPanel.SetActive(true);

            if (_settingsPanel != null)
            {
                _settingsPanel.SetActive(false);
            }
        }

        private void ShowSettings()
        {
            _mainMenuPanel.SetActive(false);
            _levelSelectPanel.SetActive(false);

            if (_settingsPanel != null)
            {
                _settingsPanel.SetActive(true);
            }
        }

        private void ValidateReferences()
        {
            if (_mainMenuPanel == null ||
                _levelSelectPanel == null ||
                _levelSelectController == null)
            {
                Debug.LogError($"{nameof(MainMenuController)} is not fully configured.", this);
                enabled = false;
            }
        }
    }
}