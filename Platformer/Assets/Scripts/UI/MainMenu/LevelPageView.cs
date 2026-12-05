using UnityEngine;
using UnityEngine.UI;

namespace VVK.UI.MainMenu
{
    public sealed class LevelPageView : MonoBehaviour
    {
        [SerializeField] private Image _previewImage;

        private void Awake()
        {
            if (_previewImage == null)
            {
                Debug.LogError($"{nameof(LevelPageView)} is missing preview image.", this);
                enabled = false;
            }
        }

        public void Bind(Sprite previewSprite)
        {
            if (_previewImage == null)
            {
                return;
            }

            gameObject.SetActive(true);

            _previewImage.sprite = previewSprite;
            _previewImage.enabled = previewSprite != null;
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}