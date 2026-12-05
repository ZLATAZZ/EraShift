using UnityEngine;
using VVK.Gameplay.Abilities;
using VVK.Gameplay.Audio;

namespace VVK.Gameplay.Player
{
    public sealed class PlayerAirDashAbility : PlayerAbilityBehaviour
    {
        [Header("Dash")]
        [SerializeField, Min(0f)] private float _dashSpeed = 18f;
        [SerializeField] private bool _cancelDownwardVelocity = true;

        private bool _usedInCurrentAirState;

        public override void Tick(in PlayerAbilityExecutionContext context)
        {
            if (!HasAbility(PlayerAbilityType.AirDash) ||
                context.IsGrounded ||
                _usedInCurrentAirState ||
                !context.Input.DashPressed)
            {
                return;
            }

            Vector3 dashDirection = ResolveDashDirection(context.Input.Move, context.PlayerTransform);

            if (dashDirection.sqrMagnitude <= 0.0001f)
            {
                return;
            }

            Motor.SetPlanarVelocity(dashDirection * _dashSpeed);

            if (_cancelDownwardVelocity && Motor.VerticalVelocity < 0f)
            {
                Motor.SetVerticalVelocity(0f);
            }

            AudioPlayer?.PlayAt(GameAudioId.AirDash, context.PlayerTransform.position);

            _usedInCurrentAirState = true;
        }

        public override void OnGrounded()
        {
            _usedInCurrentAirState = false;
        }

        private static Vector3 ResolveDashDirection(Vector2 moveInput, Transform playerTransform)
        {
            if (moveInput.sqrMagnitude <= 0.0001f)
            {
                return playerTransform.forward;
            }

            Vector3 direction =
                playerTransform.right * moveInput.x +
                playerTransform.forward * moveInput.y;

            return Vector3.ProjectOnPlane(direction, Vector3.up).normalized;
        }
    }
}