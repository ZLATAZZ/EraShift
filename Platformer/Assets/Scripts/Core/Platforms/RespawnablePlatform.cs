using System.Collections;
using UnityEngine;

namespace VVK.Core.Platforms
{
    public sealed class RespawnablePlatform : MonoBehaviour
    {
        [Header("Parts")]
        [SerializeField] private Transform[] _parts = new Transform[0];

        [Header("Collision")]
        [SerializeField] private Collider _triggerCollider;
        [SerializeField] private bool _disableColliderWhileBroken = true;

        [Header("Shake")]
        [SerializeField, Min(0f)] private float _shakeDuration = 0.6f;
        [SerializeField, Min(0f)] private float _shakeStrength = 0.05f;
        [SerializeField, Min(0f)] private float _shakeFrequency = 50f;

        [Header("Sink")]
        [SerializeField, Min(0f)] private float _sinkAmount = 0.4f;
        [SerializeField, Min(0f)] private float _sinkDuration = 0.4f;

        [Header("Respawn")]
        [SerializeField, Min(0f)] private float _respawnDelay = 2f;

        private Vector3[] _initialLocalPositions;
        private Coroutine _breakRoutine;
        private bool _isAvailable = true;

        private void Awake()
        {
            if (!ValidateConfiguration())
            {
                enabled = false;
                return;
            }

            CacheInitialPositions();
        }

        private void OnDisable()
        {
            if (_breakRoutine != null)
            {
                StopCoroutine(_breakRoutine);
                _breakRoutine = null;
            }

            RestoreParts();
            SetPartsVisible(true);
            SetTriggerEnabled(true);
            _isAvailable = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!_isAvailable)
            {
                return;
            }

            if (!other.TryGetComponent(out VVK.Gameplay.Player.PlayerTriggerTarget _))
            {
                return;
            }

            _breakRoutine = StartCoroutine(BreakRoutine());
        }

        private IEnumerator BreakRoutine()
        {
            _isAvailable = false;

            yield return ShakeRoutine();
            yield return SinkRoutine();

            SetPartsVisible(false);
            SetTriggerEnabled(!_disableColliderWhileBroken);

            yield return new WaitForSeconds(_respawnDelay);

            RestoreParts();
            SetPartsVisible(true);
            SetTriggerEnabled(true);

            _isAvailable = true;
            _breakRoutine = null;
        }

        private IEnumerator ShakeRoutine()
        {
            if (_shakeDuration <= 0f || _shakeStrength <= 0f)
            {
                yield break;
            }

            float elapsed = 0f;

            while (elapsed < _shakeDuration)
            {
                elapsed += Time.deltaTime;

                float offset = Mathf.Sin(elapsed * _shakeFrequency) * _shakeStrength;
                ApplyVerticalOffset(offset);

                yield return null;
            }

            RestoreParts();
        }

        private IEnumerator SinkRoutine()
        {
            if (_sinkDuration <= 0f || _sinkAmount <= 0f)
            {
                yield break;
            }

            float elapsed = 0f;

            while (elapsed < _sinkDuration)
            {
                elapsed += Time.deltaTime;

                float t = Mathf.Clamp01(elapsed / _sinkDuration);
                float yOffset = Mathf.Lerp(0f, -_sinkAmount, t);

                ApplyVerticalOffset(yOffset);

                yield return null;
            }
        }

        private void ApplyVerticalOffset(float offset)
        {
            for (int i = 0; i < _parts.Length; i++)
            {
                if (_parts[i] == null)
                {
                    continue;
                }

                _parts[i].localPosition = _initialLocalPositions[i] + Vector3.up * offset;
            }
        }

        private void RestoreParts()
        {
            if (_initialLocalPositions == null)
            {
                return;
            }

            for (int i = 0; i < _parts.Length; i++)
            {
                if (_parts[i] == null)
                {
                    continue;
                }

                _parts[i].localPosition = _initialLocalPositions[i];
            }
        }

        private void SetPartsVisible(bool isVisible)
        {
            for (int i = 0; i < _parts.Length; i++)
            {
                if (_parts[i] != null)
                {
                    _parts[i].gameObject.SetActive(isVisible);
                }
            }
        }

        private void SetTriggerEnabled(bool isEnabled)
        {
            if (_triggerCollider != null)
            {
                _triggerCollider.enabled = isEnabled;
            }
        }

        private void CacheInitialPositions()
        {
            _initialLocalPositions = new Vector3[_parts.Length];

            for (int i = 0; i < _parts.Length; i++)
            {
                _initialLocalPositions[i] = _parts[i] != null
                    ? _parts[i].localPosition
                    : Vector3.zero;
            }
        }

        private bool ValidateConfiguration()
        {
            if (_parts == null || _parts.Length == 0)
            {
                Debug.LogError($"{nameof(RespawnablePlatform)} requires at least one platform part.", this);
                return false;
            }

            if (_triggerCollider == null)
            {
                Debug.LogWarning($"{nameof(RespawnablePlatform)} has no trigger collider assigned.", this);
            }
            else if (!_triggerCollider.isTrigger)
            {
                Debug.LogWarning($"{nameof(RespawnablePlatform)} trigger collider should be marked as trigger.", this);
            }

            return true;
        }
    }
}