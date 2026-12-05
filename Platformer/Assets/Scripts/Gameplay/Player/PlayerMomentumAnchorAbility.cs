using UnityEngine;
using VVK.Gameplay.Abilities;

namespace VVK.Gameplay.Player
{
    public sealed class PlayerMomentumAnchorAbility : PlayerAbilityBehaviour
    {
        [Header("Detection")]
        [SerializeField] private LayerMask _anchorLayers = ~0;
        [SerializeField, Min(0f)] private float _anchorSearchRadius = 3f;
        [SerializeField, Min(1)] private int _maxOverlapResults = 16;

        [Header("Cooldown")]
        [SerializeField, Min(0f)] private float _cooldown = 0.5f;

        [Header("Vault")]
        [SerializeField, Min(0f)] private float _vaultPlanarSpeed = 16f;
        [SerializeField, Min(0f)] private float _vaultVerticalSpeed = 4.5f;

        [Header("Swing")]
        [SerializeField, Min(0f)] private float _swingPlanarSpeed = 20f;
        [SerializeField, Min(0f)] private float _swingVerticalSpeed = 6f;

        private Collider[] _overlapResults;
        private float _lastUseTime = float.NegativeInfinity;

        private void Awake()
        {
            _overlapResults = new Collider[_maxOverlapResults];
        }

        public override void Tick(in PlayerAbilityExecutionContext context)
        {
            if (!HasAbility(PlayerAbilityType.MomentumAnchor) ||
                !context.Input.AnchorPressed ||
                Time.time < _lastUseTime + _cooldown)
            {
                return;
            }

            MomentumAnchorPoint anchorPoint = FindClosestAnchor(context.PlayerTransform.position);

            if (anchorPoint == null)
            {
                return;
            }

            if (anchorPoint.Mode == AnchorTraversalMode.Vault)
            {
                ExecuteVault(anchorPoint, context);
            }
            else
            {
                ExecuteSwing(anchorPoint, context);
            }

            _lastUseTime = Time.time;
        }

        private MomentumAnchorPoint FindClosestAnchor(Vector3 playerPosition)
        {
            int hitCount = Physics.OverlapSphereNonAlloc(
                playerPosition,
                _anchorSearchRadius,
                _overlapResults,
                _anchorLayers,
                QueryTriggerInteraction.Collide);

            MomentumAnchorPoint closestAnchor = null;
            float closestSqrDistance = float.MaxValue;

            for (int i = 0; i < hitCount; i++)
            {
                Collider overlapCollider = _overlapResults[i];

                if (overlapCollider == null ||
                    !overlapCollider.TryGetComponent(out MomentumAnchorPoint anchorPoint))
                {
                    continue;
                }

                float sqrDistance = (anchorPoint.transform.position - playerPosition).sqrMagnitude;

                if (sqrDistance >= closestSqrDistance)
                {
                    continue;
                }

                closestSqrDistance = sqrDistance;
                closestAnchor = anchorPoint;
            }

            return closestAnchor;
        }

        private void ExecuteVault(MomentumAnchorPoint anchorPoint, in PlayerAbilityExecutionContext context)
        {
            Vector3 planarDirection = ResolveForwardPlanarDirection(
                anchorPoint.LaunchReference,
                context.ViewTransform,
                context.PlayerTransform);

            Motor.SetPlanarVelocity(
                planarDirection * _vaultPlanarSpeed * anchorPoint.StrengthMultiplier);

            Motor.SetVerticalVelocity(_vaultVerticalSpeed);
        }

        private void ExecuteSwing(MomentumAnchorPoint anchorPoint, in PlayerAbilityExecutionContext context)
        {
            Vector3 moveDirection = ResolveMoveDirection(context.Input.Move, context.PlayerTransform);

            Vector3 viewDirection = context.ViewTransform != null
                ? Vector3.ProjectOnPlane(context.ViewTransform.forward, Vector3.up).normalized
                : context.PlayerTransform.forward;

            Vector3 anchorDirection =
                Vector3.ProjectOnPlane(anchorPoint.LaunchReference.forward, Vector3.up).normalized;

            Vector3 blendedDirection = moveDirection + viewDirection + anchorDirection;

            if (blendedDirection.sqrMagnitude <= 0.0001f)
            {
                blendedDirection = context.PlayerTransform.forward;
            }
            else
            {
                blendedDirection.Normalize();
            }

            Motor.SetPlanarVelocity(
                blendedDirection * _swingPlanarSpeed * anchorPoint.StrengthMultiplier);

            Motor.SetVerticalVelocity(_swingVerticalSpeed);
        }

        private static Vector3 ResolveForwardPlanarDirection(
            Transform primary,
            Transform fallbackView,
            Transform fallbackPlayer)
        {
            Vector3 direction = Vector3.ProjectOnPlane(primary.forward, Vector3.up).normalized;

            if (direction.sqrMagnitude > 0.0001f)
            {
                return direction;
            }

            if (fallbackView != null)
            {
                direction = Vector3.ProjectOnPlane(fallbackView.forward, Vector3.up).normalized;

                if (direction.sqrMagnitude > 0.0001f)
                {
                    return direction;
                }
            }

            return fallbackPlayer.forward;
        }

        private static Vector3 ResolveMoveDirection(Vector2 moveInput, Transform playerTransform)
        {
            Vector3 direction =
                playerTransform.right * moveInput.x +
                playerTransform.forward * moveInput.y;

            return Vector3.ProjectOnPlane(direction, Vector3.up).normalized;
        }
    }
}