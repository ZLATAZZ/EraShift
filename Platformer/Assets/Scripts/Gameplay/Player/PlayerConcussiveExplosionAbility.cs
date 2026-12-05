using UnityEngine;
using VVK.Gameplay.Abilities;

namespace VVK.Gameplay.Player
{
    public sealed class PlayerConcussiveExplosionAbility : PlayerAbilityBehaviour
    {
        [Header("Cooldown")]
        [SerializeField, Min(0f)] private float _cooldown = 0.75f;

        [Header("Blast Origin")]
        [SerializeField, Min(0f)] private float _blastBackOffset = 1.35f;
        [SerializeField, Min(0f)] private float _blastDownOffset = 0.6f;

        [Header("Impulse")]
        [SerializeField, Min(0f)] private float _planarImpulse = 18f;
        [SerializeField, Min(0f)] private float _verticalVelocity = 6f;

        private float _lastUseTime = float.NegativeInfinity;

        public override void Tick(in PlayerAbilityExecutionContext context)
        {
            if (!HasAbility(PlayerAbilityType.ConcussiveExplosion) ||
                !context.Input.ExplosionPressed ||
                Time.time < _lastUseTime + _cooldown)
            {
                return;
            }

            Transform viewTransform = context.ViewTransform != null
                ? context.ViewTransform
                : context.PlayerTransform;

            Vector3 blastOrigin =
                context.PlayerTransform.position
                - viewTransform.forward * _blastBackOffset
                - Vector3.up * _blastDownOffset;

            Vector3 planarDirection = ResolvePlanarDirection(
                context.PlayerTransform.position,
                blastOrigin,
                viewTransform,
                context.PlayerTransform);

            Motor.SetPlanarVelocity(planarDirection * _planarImpulse);

            if (Motor.VerticalVelocity < _verticalVelocity)
            {
                Motor.SetVerticalVelocity(_verticalVelocity);
            }

            _lastUseTime = Time.time;
        }

        private static Vector3 ResolvePlanarDirection(
            Vector3 playerPosition,
            Vector3 blastOrigin,
            Transform viewTransform,
            Transform playerTransform)
        {
            Vector3 awayFromBlast = playerPosition - blastOrigin;
            Vector3 direction = Vector3.ProjectOnPlane(awayFromBlast, Vector3.up).normalized;

            if (direction.sqrMagnitude > 0.0001f)
            {
                return direction;
            }

            direction = Vector3.ProjectOnPlane(viewTransform.forward, Vector3.up).normalized;

            return direction.sqrMagnitude > 0.0001f
                ? direction
                : playerTransform.forward;
        }
    }
}