using UnityEngine;
using VVK.Gameplay.Abilities;
using VVK.Gameplay.Audio;
using VVK.Gameplay.Pause;
using Zenject;

namespace VVK.Gameplay.Player
{
    public sealed class PlayerTeleportTowardCrosshairAbility : PlayerAbilityBehaviour
    {
        [Header("References")]
        [SerializeField] private TeleportTargetResolver _targetResolver;
        [SerializeField] private TeleportAimView _aimView;

        [Header("Settings")]
        [SerializeField, Min(0f)] private float _cooldown = 0.75f;

        private IGamePauseBlocker _pauseBlocker;

        private float _lastUseTime = float.NegativeInfinity;
        private bool _isAiming;
        private TeleportAimResult _currentAimResult;

        [Inject]
        public void ConstructPauseBlocker(IGamePauseBlocker pauseBlocker)
        {
            _pauseBlocker = pauseBlocker;
        }

        public override void Tick(in PlayerAbilityExecutionContext context)
        {
            if (!CanUseTeleport(context))
            {
                StopAiming();
                return;
            }

            if (context.Input.TeleportPressed)
            {
                TryStartAiming();
            }

            if (!_isAiming)
            {
                return;
            }

            if (context.Input.TeleportCancelled)
            {
                StopAiming();
                return;
            }

            if (context.Input.TeleportHeld)
            {
                UpdateAim(context);
            }

            if (context.Input.TeleportReleased)
            {
                TryCompleteTeleport(context.PlayerTransform);
                StopAiming();
            }
        }

        private bool CanUseTeleport(in PlayerAbilityExecutionContext context)
        {
            return
                HasAbility(PlayerAbilityType.TeleportTowardMouse) &&
                context.PlayerTransform != null &&
                context.ViewTransform != null &&
                _targetResolver != null;
        }

        private void TryStartAiming()
        {
            if (Time.time < _lastUseTime + _cooldown)
            {
                return;
            }

            _isAiming = true;
            _pauseBlocker?.Block(this);
        }

        private void UpdateAim(in PlayerAbilityExecutionContext context)
        {
            _currentAimResult = _targetResolver.Resolve(
                context.PlayerTransform,
                context.ViewTransform,
                Motor.Controller);

            _aimView?.Show(_currentAimResult);
        }

        private void TryCompleteTeleport(Transform playerTransform)
        {
            if (Time.time < _lastUseTime + _cooldown ||
                !_currentAimResult.IsValid)
            {
                return;
            }

            Motor.Teleport(_currentAimResult.TargetPosition);
            Motor.ResetMotion();

            Vector3 soundPosition = playerTransform != null
                ? playerTransform.position
                : _currentAimResult.TargetPosition;

            AudioPlayer?.PlayAt(GameAudioId.Teleport, soundPosition);

            _lastUseTime = Time.time;
        }

        private void StopAiming()
        {
            if (!_isAiming)
            {
                return;
            }

            _isAiming = false;
            _pauseBlocker?.Unblock(this);
            _aimView?.Hide();
        }

        private void OnDisable()
        {
            _pauseBlocker?.Unblock(this);
        }
    }
}