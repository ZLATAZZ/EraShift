using UnityEngine;
using UnityEngine.UI;

namespace VVK.UI.Pause
{
    public sealed class PauseMenuView : MonoBehaviour
    {
        [Header("Root")]
        [SerializeField] private GameObject _root;

        [Header("Buttons")]
        [SerializeField] private Button _resumeButton;
        [SerializeField] private Button _mainMenuButton;
        [SerializeField] private Button _quitButton;

        public Button ResumeButton => _resumeButton;
        public Button MainMenuButton => _mainMenuButton;
        public Button QuitButton => _quitButton;

        private void Awake()
        {
            ValidateReferences();
            Hide();
        }

        public void Show()
        {
            _root.SetActive(true);
        }

        public void Hide()
        {
            _root.SetActive(false);
        }

        private void ValidateReferences()
        {
            if (_root == null ||
                _resumeButton == null ||
                _mainMenuButton == null ||
                _quitButton == null)
            {
                Debug.LogError($"{nameof(PauseMenuView)} is not fully configured.", this);
                enabled = false;
            }
        }
    }
}