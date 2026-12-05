using UnityEngine;

namespace VVK.Gameplay.Player
{
    public sealed class TeleportTargetResolver : MonoBehaviour
    {
        [Header("Layers")]
        [SerializeField] private LayerMask _aimHitLayers = ~0;
        [SerializeField] private LayerMask _groundLayers = ~0;
        [SerializeField] private LayerMask _obstructionLayers = ~0;

        [Header("Distance")]
        [SerializeField, Min(0f)] private float _maxTeleportDistance = 8f;
        [SerializeField, Min(0f)] private float _surfacePadding = 0.35f;

        [Header("Ground Check")]
        [SerializeField] private bool _requireGroundBelow = true;
        [SerializeField, Min(0f)] private float _groundCheckHeight = 2f;
        [SerializeField, Min(0f)] private float _groundCheckDistance = 5f;
        [SerializeField, Range(0f, 89f)] private float _maxGroundAngle = 55f;

        [Header("Safety")]
        [SerializeField, Min(1)] private int _backstepCount = 10;
        [SerializeField, Min(0f)] private float _minTeleportDistance = 0.25f;
        [SerializeField, Min(0f)] private float _capsuleRadiusPadding = 0.03f;
        [SerializeField, Min(0f)] private float _capsuleHeightPadding = 0.05f;

        public TeleportAimResult Resolve(
            Transform playerTransform,
            Transform viewTransform,
            CharacterController controller)
        {
            if (playerTransform == null || viewTransform == null || controller == null)
            {
                return TeleportAimResult.Invalid(Vector3.zero, Vector3.zero);
            }

            Vector3 currentPosition = playerTransform.position;
            Vector3 aimDirection = viewTransform.forward.normalized;
            Vector3 lineStartPosition = viewTransform.position;

            Vector3 desiredPosition = ResolveDesiredPosition(
                currentPosition,
                lineStartPosition,
                aimDirection);

            if (_requireGroundBelow &&
                !TrySnapToGround(controller, desiredPosition, out desiredPosition))
            {
                return TeleportAimResult.Invalid(lineStartPosition, desiredPosition);
            }

            Vector3 safePosition = ResolveSafeTeleportPosition(
                controller,
                currentPosition,
                desiredPosition);

            bool hasMovedEnough =
                (safePosition - currentPosition).sqrMagnitude >=
                _minTeleportDistance * _minTeleportDistance;

            bool isValid =
                hasMovedEnough &&
                !IsObstructedAt(controller, safePosition);

            return new TeleportAimResult(
                isValid,
                lineStartPosition,
                safePosition,
                desiredPosition);
        }

        private Vector3 ResolveDesiredPosition(
            Vector3 currentPosition,
            Vector3 lineStartPosition,
            Vector3 aimDirection)
        {
            Vector3 desiredPosition = currentPosition + aimDirection * _maxTeleportDistance;
            Ray aimRay = new(lineStartPosition, aimDirection);

            if (Physics.Raycast(
                    aimRay,
                    out RaycastHit aimHit,
                    _maxTeleportDistance,
                    _aimHitLayers,
                    QueryTriggerInteraction.Ignore))
            {
                desiredPosition = aimHit.point - aimDirection * _surfacePadding;
            }

            return desiredPosition;
        }

        private bool TrySnapToGround(
            CharacterController controller,
            Vector3 position,
            out Vector3 groundedPosition)
        {
            Vector3 rayStart = position + Vector3.up * _groundCheckHeight;
            float rayDistance = _groundCheckHeight + _groundCheckDistance;

            bool hasGround = Physics.Raycast(
                rayStart,
                Vector3.down,
                out RaycastHit groundHit,
                rayDistance,
                _groundLayers,
                QueryTriggerInteraction.Ignore);

            if (!hasGround)
            {
                groundedPosition = position;
                return false;
            }

            float groundAngle = Vector3.Angle(groundHit.normal, Vector3.up);

            if (groundAngle > _maxGroundAngle)
            {
                groundedPosition = position;
                return false;
            }

            groundedPosition = CalculateRootPositionOnGround(controller, groundHit.point);
            return true;
        }

        private Vector3 ResolveSafeTeleportPosition(
            CharacterController controller,
            Vector3 currentPosition,
            Vector3 desiredPosition)
        {
            if (!IsObstructedAt(controller, desiredPosition))
            {
                return desiredPosition;
            }

            Vector3 direction = desiredPosition - currentPosition;

            if (direction.sqrMagnitude <= 0.0001f)
            {
                return currentPosition;
            }

            float stepDistance = direction.magnitude / _backstepCount;
            Vector3 normalizedDirection = direction.normalized;

            for (int i = 1; i <= _backstepCount; i++)
            {
                Vector3 candidate = desiredPosition - normalizedDirection * stepDistance * i;

                if (!IsObstructedAt(controller, candidate))
                {
                    return candidate;
                }
            }

            return currentPosition;
        }

        private bool IsObstructedAt(CharacterController controller, Vector3 worldPosition)
        {
            float radius = Mathf.Max(0.01f, controller.radius - _capsuleRadiusPadding);

            float height = Mathf.Max(
                radius * 2f,
                controller.height - _capsuleHeightPadding);

            Vector3 center = worldPosition + controller.center;
            float halfSegment = Mathf.Max(0f, height * 0.5f - radius);

            Vector3 bottom = center - Vector3.up * halfSegment;
            Vector3 top = center + Vector3.up * halfSegment;

            return Physics.CheckCapsule(
                bottom,
                top,
                radius,
                _obstructionLayers,
                QueryTriggerInteraction.Ignore);
        }

        private static Vector3 CalculateRootPositionOnGround(
            CharacterController controller,
            Vector3 groundPoint)
        {
            float groundOffset = Mathf.Max(controller.skinWidth, 0.03f);

            float rootYOffset =
                controller.height * 0.5f -
                controller.center.y +
                groundOffset;

            return new Vector3(
                groundPoint.x,
                groundPoint.y + rootYOffset,
                groundPoint.z);
        }
    }
}