using UnityEngine;
using UnityEngine.UI;

namespace VVK.Gameplay.UI
{
    public sealed class CrosshairView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private RectTransform _root;
        [SerializeField] private Image _image;

        [Header("Visual")]
        [SerializeField, Min(0f)] private float _size = 6f;
        [SerializeField] private Color _color = Color.white;

        private void Awake()
        {
            if (_root == null || _image == null)
            {
                Debug.LogError($"{nameof(CrosshairView)} is not configured.", this);
                enabled = false;
                return;
            }

            ConfigureRoot();
            ConfigureImage();
        }

        private void ConfigureRoot()
        {
            _root.anchorMin = new Vector2(0.5f, 0.5f);
            _root.anchorMax = new Vector2(0.5f, 0.5f);
            _root.pivot = new Vector2(0.5f, 0.5f);
            _root.anchoredPosition = Vector2.zero;
            _root.sizeDelta = new Vector2(_size, _size);
        }

        private void ConfigureImage()
        {
            _image.color = _color;
            _image.raycastTarget = false;
        }
    }
}