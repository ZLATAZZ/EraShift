using UnityEngine;
using VVK.Core.Platforms;

namespace VVK.Gameplay.Player
{
    public sealed class PlayerMovingPlatformTracker : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CharacterController _controller;

        [Header("Ground Check")]
        [SerializeField] private LayerMask _platformLayers;
        [SerializeField, Min(0f)] private float _groundCheckDistance = 0.25f;
        [SerializeField, Min(0f)] private float _groundCheckRadiusPadding = 0.05f;
        [SerializeField, Min(0f)] private float _groundCheckStartOffset = 0.05f;

        private IMovingPlatform _currentPlatform;

        private void Awake()
        {
            if (_controller == null)
            {
                Debug.LogError($"{nameof(PlayerMovingPlatformTracker)} requires CharacterController.", this);
                enabled = false;
            }
        }

        private void LateUpdate()
        {
            UpdateCurrentPlatform();
            MoveWithCurrentPlatform();
        }

        private void UpdateCurrentPlatform()
        {
            _currentPlatform = null;

            Vector3 sphereCenter = GetBottomSphereCenter();
            float radius = Mathf.Max(0.01f, _controller.radius - _groundCheckRadiusPadding);

            bool hasHit = Physics.SphereCast(
                sphereCenter + Vector3.up * _groundCheckStartOffset,
                radius,
                Vector3.down,
                out RaycastHit hit,
                _groundCheckDistance + _groundCheckStartOffset,
                _platformLayers,
                QueryTriggerInteraction.Ignore);

            if (!hasHit)
            {
                return;
            }

            if (!hit.collider.TryGetComponent(out MovingPlatformSurface surface))
            {
                return;
            }

            _currentPlatform = surface.Platform;
        }

        private void MoveWithCurrentPlatform()
        {
            if (_currentPlatform == null)
            {
                return;
            }

            Vector3 platformDelta = _currentPlatform.DeltaPosition;

            if (platformDelta.sqrMagnitude <= 0.000001f)
            {
                return;
            }

            _controller.Move(platformDelta);
        }

        private Vector3 GetBottomSphereCenter()
        {
            Vector3 worldCenter = transform.position + _controller.center;
            float halfSegment = Mathf.Max(0f, _controller.height * 0.5f - _controller.radius);

            return worldCenter - Vector3.up * halfSegment;
        }
    }
}