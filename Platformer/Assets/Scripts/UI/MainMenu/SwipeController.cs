using UnityEngine;

namespace VVK.UI.MainMenu
{
    public sealed class SwipeController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private RectTransform _viewport;
        [SerializeField] private RectTransform _levelPagesRoot;

        [Header("Pages")]
        [SerializeField, Min(1)] private int _pageCount = 1;

        [Header("Animation")]
        [SerializeField, Min(0f)] private float _tweenTime = 0.35f;
        [SerializeField] private LeanTweenType _tweenType = LeanTweenType.easeOutCubic;

        private int _currentPage;
        private Vector2 _startAnchoredPosition;

        private int MaxPageIndex => Mathf.Max(0, _pageCount - 1);

        private void Awake()
        {
            if (!ValidateReferences())
            {
                enabled = false;
                return;
            }

            _startAnchoredPosition = _levelPagesRoot.anchoredPosition;
            _currentPage = 0;
        }

        private void OnDisable()
        {
            if (_levelPagesRoot != null)
            {
                LeanTween.cancel(_levelPagesRoot.gameObject);
            }
        }

        public void ConfigurePageCount(int pageCount)
        {
            _pageCount = Mathf.Max(1, pageCount);
            _currentPage = Mathf.Clamp(_currentPage, 0, MaxPageIndex);
        }

        public void Next()
        {
            SetPage(_currentPage + 1, true);
        }

        public void Previous()
        {
            SetPage(_currentPage - 1, true);
        }

        public void SetPage(int pageIndex)
        {
            SetPage(pageIndex, false);
        }

        private void SetPage(int pageIndex, bool animate)
        {
            _currentPage = Mathf.Clamp(pageIndex, 0, MaxPageIndex);

            Vector2 targetPosition = CalculatePagePosition(_currentPage);

            LeanTween.cancel(_levelPagesRoot.gameObject);

            if (!animate || _tweenTime <= 0f)
            {
                _levelPagesRoot.anchoredPosition = targetPosition;
                return;
            }

            LeanTween
                .value(
                    _levelPagesRoot.gameObject,
                    _levelPagesRoot.anchoredPosition,
                    targetPosition,
                    _tweenTime)
                .setEase(_tweenType)
                .setOnUpdate((Vector2 value) =>
                {
                    _levelPagesRoot.anchoredPosition = value;
                });
        }

        private Vector2 CalculatePagePosition(int pageIndex)
        {
            float pageWidth = _viewport.rect.width;
            return _startAnchoredPosition + Vector2.left * pageWidth * pageIndex;
        }

        private bool ValidateReferences()
        {
            if (_viewport == null || _levelPagesRoot == null)
            {
                Debug.LogError($"{nameof(SwipeController)} is not fully configured.", this);
                return false;
            }

            return true;
        }
    }
}