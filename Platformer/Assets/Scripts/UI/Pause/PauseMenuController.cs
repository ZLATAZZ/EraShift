using UnityEngine;
using VVK.Core.Progress;
using VVK.Core.SceneManagement;
using VVK.Gameplay.Levels;
using VVK.Gameplay.Pause;
using VVK.Gameplay.Player;
using Zenject;

namespace VVK.UI.Pause
{
    public sealed class PauseMenuController : MonoBehaviour
    {
        [Header("View")]
        [SerializeField] private PauseMenuView _view;

        private IGamePauseService _pauseService;
        private IGameProgressService _progressService;
        private ISceneLoader _sceneLoader;
        private LevelCatalog _levelCatalog;
        private IPlayerControlLockService _controlLockService;

        [Inject]
        public void Construct(
            IGamePauseService pauseService,
            IGameProgressService progressService,
            ISceneLoader sceneLoader,
            LevelCatalog levelCatalog,
            IPlayerControlLockService controlLockService)
        {
            _pauseService = pauseService;
            _progressService = progressService;
            _sceneLoader = sceneLoader;
            _levelCatalog = levelCatalog;
            _controlLockService = controlLockService;
        }

        private void Awake()
        {
            if (_view == null)
            {
                Debug.LogError($"{nameof(PauseMenuController)} is missing view.", this);
                enabled = false;
                return;
            }

            AddListeners();
        }

        private void OnEnable()
        {
            if (_pauseService != null)
            {
                _pauseService.Changed += OnPauseChanged;
            }
        }

        private void OnDisable()
        {
            if (_pauseService != null)
            {
                _pauseService.Changed -= OnPauseChanged;
            }
        }

        private void OnDestroy()
        {
            RemoveListeners();
            _controlLockService?.Unlock(this);
        }

        private void AddListeners()
        {
            _view.ResumeButton.onClick.AddListener(OnResumeClicked);
            _view.MainMenuButton.onClick.AddListener(OnMainMenuClicked);
            _view.QuitButton.onClick.AddListener(OnQuitClicked);
        }

        private void RemoveListeners()
        {
            if (_view == null)
            {
                return;
            }

            _view.ResumeButton.onClick.RemoveListener(OnResumeClicked);
            _view.MainMenuButton.onClick.RemoveListener(OnMainMenuClicked);
            _view.QuitButton.onClick.RemoveListener(OnQuitClicked);
        }

        private void OnPauseChanged(bool isPaused)
        {
            if (isPaused)
            {
                _view.Show();
                _controlLockService?.Lock(this);
                UnlockCursor();
                return;
            }

            _view.Hide();
            _controlLockService?.Unlock(this);
            LockCursor();
        }

        private void OnResumeClicked()
        {
            _pauseService.Resume();
        }

        private void OnMainMenuClicked()
        {
            _progressService.Save();

            _pauseService.Resume();
            _controlLockService?.Unlock(this);

            _sceneLoader.LoadScene(_levelCatalog.MainMenuSceneName);
        }

        private void OnQuitClicked()
        {
            _progressService.Save();

            _pauseService.Resume();
            _controlLockService?.Unlock(this);

            Application.Quit();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }

        private static void UnlockCursor()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private static void LockCursor()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}