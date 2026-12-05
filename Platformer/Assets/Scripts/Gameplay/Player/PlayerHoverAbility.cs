using UnityEngine;
using VVK.Gameplay.Abilities;
using VVK.Gameplay.Audio;

namespace VVK.Gameplay.Player
{
    public sealed class PlayerHoverAbility : PlayerAbilityBehaviour
    {
        [Header("Hover")]
        [SerializeField, Min(0f)] private float _hoverDuration = 0.35f;
        [SerializeField, Range(0f, 1f)] private float _hoverGravityMultiplier = 0.15f;
        [SerializeField, Min(0f)] private float _verticalApproachSpeed = 16f;
        [SerializeField, Min(0f)] private float _microJumpVelocity = 1.75f;

        private float _remainingHoverTime;
        private bool _usedInCurrentAirState;
        private bool _isActive;

        public override void Tick(in PlayerAbilityExecutionContext context)
        {
            if (!HasAbility(PlayerAbilityType.Hover))
            {
                ResetHover();
                return;
            }

            if (context.IsGrounded)
            {
                return;
            }

            if (!_isActive && !_usedInCurrentAirState && context.Input.HoverHeld)
            {
                ActivateHover(context.PlayerTransform.position);
            }

            if (!_isActive)
            {
                return;
            }

            if (!context.Input.HoverHeld)
            {
                _isActive = false;
                return;
            }

            _remainingHoverTime -= context.DeltaTime;

            if (_remainingHoverTime <= 0f)
            {
                _isActive = false;
                return;
            }

            Motor.SetGravityMultiplier(_hoverGravityMultiplier);

            float verticalVelocity = Mathf.MoveTowards(
                Motor.VerticalVelocity,
                0f,
                _verticalApproachSpeed * context.DeltaTime);

            Motor.SetVerticalVelocity(verticalVelocity);
        }

        public override void OnGrounded()
        {
            ResetHover();
        }

        private void ActivateHover(Vector3 position)
        {
            _isActive = true;
            _usedInCurrentAirState = true;
            _remainingHoverTime = _hoverDuration;

            if (Motor.VerticalVelocity < _microJumpVelocity)
            {
                Motor.SetVerticalVelocity(_microJumpVelocity);
            }

            AudioPlayer?.PlayAt(GameAudioId.Hover, position);
        }

        private void ResetHover()
        {
            _remainingHoverTime = 0f;
            _usedInCurrentAirState = false;
            _isActive = false;
        }
    }
}