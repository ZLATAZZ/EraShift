using System;
using System.Collections;
using TMPro;
using UnityEngine;

namespace VVK.Gameplay.Levels
{
    public sealed class MainGameTransitionView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private TMP_Text _titleText;
        [SerializeField] private TMP_Text _instructionText;

        [Header("Timing")]
        [SerializeField, Min(0f)] private float _fadeInTime = 0.25f;
        [SerializeField, Min(0f)] private float _holdTime = 1.25f;
        [SerializeField, Min(0f)] private float _fadeOutTime = 0.25f;

        private Coroutine _currentRoutine;

        private void Awake()
        {
            ValidateReferences();
            HideInstant();
        }

        public Coroutine PlayIntro(string title, string instruction)
        {
            return Play(title, instruction, null);
        }

        public Coroutine PlayTransition(string title, string instruction, Action middleAction)
        {
            return Play(title, instruction, middleAction);
        }

        public Coroutine PlayFinal(string title)
        {
            return Play(title, string.Empty, null);
        }

        private Coroutine Play(string title, string instruction, Action middleAction)
        {
            if (_currentRoutine != null)
            {
                StopCoroutine(_currentRoutine);
            }

            _currentRoutine = StartCoroutine(PlayRoutine(title, instruction, middleAction));
            return _currentRoutine;
        }

        private IEnumerator PlayRoutine(string title, string instruction, Action middleAction)
        {
            SetText(title, instruction);
            ForceCanvasRefresh();

            ShowInstantTransparent();

            yield return Fade(0f, 1f, _fadeInTime);
            yield return new WaitForSeconds(_holdTime);

            middleAction?.Invoke();

            yield return Fade(1f, 0f, _fadeOutTime);

            HideInstant();
            ClearText();

            _currentRoutine = null;
        }

        private void SetText(string title, string instruction)
        {
            if (_titleText != null)
            {
                _titleText.text = title ?? string.Empty;
            }

            if (_instructionText != null)
            {
                _instructionText.text = instruction ?? string.Empty;
            }
        }

        private void ClearText()
        {
            SetText(string.Empty, string.Empty);
        }

        private void ShowInstantTransparent()
        {
            _canvasGroup.gameObject.SetActive(true);
            _canvasGroup.alpha = 0f;
            _canvasGroup.blocksRaycasts = true;
            _canvasGroup.interactable = false;
        }

        private void HideInstant()
        {
            if (_canvasGroup == null)
            {
                return;
            }

            _canvasGroup.alpha = 0f;
            _canvasGroup.blocksRaycasts = false;
            _canvasGroup.interactable = false;
            _canvasGroup.gameObject.SetActive(false);
        }

        private IEnumerator Fade(float from, float to, float duration)
        {
            if (duration <= 0f)
            {
                _canvasGroup.alpha = to;
                yield break;
            }

            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                _canvasGroup.alpha = Mathf.Lerp(from, to, t);
                yield return null;
            }

            _canvasGroup.alpha = to;
        }

        private static void ForceCanvasRefresh()
        {
            Canvas.ForceUpdateCanvases();
        }

        private void ValidateReferences()
        {
            if (_canvasGroup == null ||
                _titleText == null ||
                _instructionText == null)
            {
                Debug.LogError($"{nameof(MainGameTransitionView)} is not fully configured.", this);
                enabled = false;
            }
        }
    }
}