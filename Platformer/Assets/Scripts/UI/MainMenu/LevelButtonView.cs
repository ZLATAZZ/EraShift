using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace VVK.UI.MainMenu
{
    public sealed class LevelButtonView : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private TMP_Text _label;

        private void Awake()
        {
            if (_button == null || _label == null)
            {
                Debug.LogError($"{nameof(LevelButtonView)} is not fully configured.", this);
                enabled = false;
            }
        }

        public void Bind(string labelText, bool isUnlocked, UnityAction onClick)
        {
            if (_button == null || _label == null)
            {
                return;
            }

            _label.text = labelText;
            _button.interactable = isUnlocked;

            _button.onClick.RemoveAllListeners();

            if (isUnlocked && onClick != null)
            {
                _button.onClick.AddListener(onClick);
            }
        }

        public void Unbind()
        {
            if (_button == null)
            {
                return;
            }

            _button.onClick.RemoveAllListeners();
            _button.interactable = false;
        }

        private void OnDestroy()
        {
            Unbind();
        }
    }
}