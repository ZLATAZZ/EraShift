using UnityEngine;
using VVK.Gameplay.Abilities;
using VVK.Gameplay.Audio;
using VVK.Gameplay.Input;
using Zenject;

namespace VVK.Gameplay.Player
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerMovementMotor))]
    public sealed class PlayerMovement : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform _viewTransform;
        [SerializeField] private PlayerAnimationController _animationController;
        [SerializeField] private PlayerAbilityRunner _abilityRunner;
        [SerializeField] private PlayerFootstepAudio _footstepAudio;

        private IPlayerInputReader _inputReader;
        private IPlayerAbilityReader _abilityReader;
        private IPlayerControlLockService _controlLockService;
        private IGameAudioPlayer _audioPlayer;
        private FirstPersonMovementSettings _settings;
        private PlayerMovementMotor _motor;

        private int _remainingAirJumps;

        [Inject]
        public void Construct(
            IPlayerInputReader inputReader,
            IPlayerAbilityReader abilityReader,
            IPlayerControlLockService controlLockService,
            IGameAudioPlayer audioPlayer,
            FirstPersonMovementSettings settings,
            PlayerMovementMotor motor)
        {
            _inputReader = inputReader;
            _abilityReader = abilityReader;
            _controlLockService = controlLockService;
            _audioPlayer = audioPlayer;
            _settings = settings;
            _motor = motor;
        }

        private void Awake()
        {
            ValidateReferences();
        }

        private void Start()
        {
            _animationController?.ResetState();
        }

        private void Update()
        {
            if (_controlLockService.IsLocked)
            {
                TickLockedState();
                return;
            }

            PlayerInputState input = _inputReader.Read();

            _motor.BeginFrame();

            bool wasGroundedAtFrameStart = _motor.IsGrounded;

            if (wasGroundedAtFrameStart)
            {
                ResetAirJumps();

                if (_motor.VerticalVelocity < 0f)
                {
                    _motor.SetVerticalVelocity(_settings.GroundedVerticalVelocity);
                }
            }

            if (input.JumpPressed)
            {
                TryJump(wasGroundedAtFrameStart);
            }

            PlayerAbilityExecutionContext context = new PlayerAbilityExecutionContext(
                input,
                _motor,
                _viewTransform,
                wasGroundedAtFrameStart,
                Time.deltaTime);

            _abilityRunner.Tick(context);

            _motor.ApplyGravity(_settings.Gravity, Time.deltaTime);
            Move(input, wasGroundedAtFrameStart);
            _motor.DecayPlanarVelocity(Time.deltaTime);

            bool isGroundedAfterMove = _motor.IsGrounded;

            if (isGroundedAfterMove)
            {
                ResetAirJumps();
                _abilityRunner.NotifyGrounded();
            }

            _animationController?.Tick(input, isGroundedAfterMove, Time.deltaTime);
        }

        private void TickLockedState()
        {
            _motor.BeginFrame();

            if (_motor.IsGrounded && _motor.VerticalVelocity < 0f)
            {
                _motor.SetVerticalVelocity(_settings.GroundedVerticalVelocity);
            }

            _motor.ApplyGravity(_settings.Gravity, Time.deltaTime);
            _motor.Move(Vector3.zero, Time.deltaTime);
            _motor.DecayPlanarVelocity(Time.deltaTime);

            _animationController?.Tick(PlayerInputState.Empty, _motor.IsGrounded, Time.deltaTime);
        }

        private void ResetAirJumps()
        {
            _remainingAirJumps = _abilityReader.Has(PlayerAbilityType.DoubleJump)
                ? _settings.DoubleJumpCount
                : 0;
        }

        private void TryJump(bool isGrounded)
        {
            if (!isGrounded && _remainingAirJumps <= 0)
            {
                return;
            }

            bool isAirJump = !isGrounded;

            if (isAirJump)
            {
                _remainingAirJumps--;
            }

            float jumpVelocity = Mathf.Sqrt(_settings.JumpHeight * -2f * _settings.Gravity);
            _motor.SetVerticalVelocity(jumpVelocity);

            _audioPlayer?.PlayAt(GameAudioId.Jump, transform.position);
        }

        private void Move(PlayerInputState input, bool isGrounded)
        {
            Vector3 direction = transform.right * input.Move.x + transform.forward * input.Move.y;

            if (direction.sqrMagnitude > 1f)
            {
                direction.Normalize();
            }

            float speed = input.RunHeld ? _settings.RunSpeed : _settings.WalkSpeed;
            float control = isGrounded ? 1f : _settings.AirControlMultiplier;
            Vector3 horizontalVelocity = direction * speed * control;

            _motor.Move(horizontalVelocity, Time.deltaTime);

            _footstepAudio.Tick(input, isGrounded, transform.position);
        }

        private void ValidateReferences()
        {
            if (_viewTransform == null)
            {
                Debug.LogError($"{nameof(PlayerMovement)} is missing view transform.", this);
                enabled = false;
                return;
            }

            if (_abilityRunner == null)
            {
                Debug.LogError($"{nameof(PlayerMovement)} is missing ability runner.", this);
                enabled = false;
                return;
            }

            if (_footstepAudio == null)
            {
                Debug.LogError($"{nameof(PlayerMovement)} is missing footstep audio.", this);
                enabled = false;
                return;
            }

            if (_animationController == null)
            {
                Debug.LogWarning($"{nameof(PlayerMovement)} has no animation controller assigned.", this);
            }
        }
    }
}