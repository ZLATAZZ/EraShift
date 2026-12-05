using System.Collections;
using UnityEngine;
using VVK.Core.SceneManagement;
using VVK.Gameplay.Audio;
using Zenject;

namespace VVK.Gameplay.Levels
{
    public sealed class LevelFlowController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private MainGameTransitionView _transitionView;

        private LevelCatalog _levelCatalog;
        private ILevelSessionService _levelSessionService;
        private LevelCompletionController _levelCompletionController;
        private LevelRuntimeLoader _levelRuntimeLoader;
        private IGameAudioPlayer _audioPlayer;
        private ISceneLoader _sceneLoader;

        private bool _isTransitioning;

        [Inject]
        public void Construct(
            LevelCatalog levelCatalog,
            ILevelSessionService levelSessionService,
            LevelCompletionController levelCompletionController,
            LevelRuntimeLoader levelRuntimeLoader,
            IGameAudioPlayer audioPlayer,
            ISceneLoader sceneLoader)
        {
            _levelCatalog = levelCatalog;
            _levelSessionService = levelSessionService;
            _levelCompletionController = levelCompletionController;
            _levelRuntimeLoader = levelRuntimeLoader;
            _audioPlayer = audioPlayer;
            _sceneLoader = sceneLoader;
        }

        private IEnumerator Start()
        {
            yield return null;

            if (_transitionView == null)
            {
                Debug.LogError($"{nameof(LevelFlowController)} is missing transition view.", this);
                yield break;
            }

            LevelDefinition currentLevel = GetCurrentLevel();

            yield return _transitionView.PlayIntro(
                currentLevel.DisplayName,
                currentLevel.DisplayInstructions);
        }

        public void CompleteCurrentLevelAndAdvance()
        {
            if (_isTransitioning)
            {
                return;
            }

            StartCoroutine(CompleteAndAdvanceRoutine());
        }

        public void CompleteGameAndReturnToMainMenu()
        {
            if (_isTransitioning)
            {
                return;
            }

            StartCoroutine(CompleteGameAndReturnRoutine());
        }

        private IEnumerator CompleteAndAdvanceRoutine()
        {
            _isTransitioning = true;

            int currentLevelIndex = GetClampedSelectedLevelIndex();
            bool hasNextLevel = currentLevelIndex < _levelCatalog.Count - 1;

            _levelCompletionController.CompleteCurrentLevel();

            if (!hasNextLevel)
            {
                yield return PlayFinalAndReturnToMainMenu();
                yield break;
            }

            int nextLevelIndex = currentLevelIndex + 1;
            LevelDefinition nextLevel = _levelCatalog.GetLevel(nextLevelIndex);

            _audioPlayer?.Play(GameAudioId.LevelTransition);

            yield return _transitionView.PlayTransition(
                nextLevel.DisplayName,
                nextLevel.DisplayInstructions,
                () => _levelRuntimeLoader.LoadLevel(nextLevelIndex));

            _isTransitioning = false;
        }

        private IEnumerator CompleteGameAndReturnRoutine()
        {
            _isTransitioning = true;

            _levelCompletionController.CompleteCurrentLevel();

            yield return PlayFinalAndReturnToMainMenu();
        }

        private IEnumerator PlayFinalAndReturnToMainMenu()
        {
            _audioPlayer?.Play(GameAudioId.LevelTransition);

            if (_transitionView != null)
            {
                yield return _transitionView.PlayFinal("ALL LEVELS COMPLETE");
            }

            Time.timeScale = 1f;
            _sceneLoader.LoadScene(_levelCatalog.MainMenuSceneName);
        }

        private LevelDefinition GetCurrentLevel()
        {
            int currentLevelIndex = GetClampedSelectedLevelIndex();
            return _levelCatalog.GetLevel(currentLevelIndex);
        }

        private int GetClampedSelectedLevelIndex()
        {
            if (_levelCatalog.Count <= 0)
            {
                return 0;
            }

            return Mathf.Clamp(
                _levelSessionService.SelectedLevelIndex,
                0,
                _levelCatalog.Count - 1);
        }
    }
}