using UnityEngine;
using VVK.Gameplay.Input;

namespace VVK.Gameplay.Player
{
    public sealed class PlayerAnimationController : MonoBehaviour
    {
        private static readonly int BlendHash = Animator.StringToHash("Blend");
        private static readonly int JumpHash = Animator.StringToHash("Jump");

        [Header("References")]
        [SerializeField] private Animator _animator;

        [Header("Blend")]
        [SerializeField, Min(0f)] private float _walkBlendValue = 0.5f;
        [SerializeField, Min(0f)] private float _runBlendValue = 1f;
        [SerializeField, Min(0f)] private float _blendSmoothTime = 0.08f;

        [Header("Airborne")]
        [SerializeField, Min(0f)] private float _airborneThreshold = 0.05f;

        private float _currentBlend;
        private float _blendVelocity;
        private float _airborneTime;

        private void Awake()
        {
            if (_animator == null)
            {
                Debug.LogError($"{nameof(PlayerAnimationController)} is missing Animator.", this);
                enabled = false;
            }
        }

        public void Tick(PlayerInputState input, bool isGrounded, float deltaTime)
        {
            if (_animator == null)
            {
                return;
            }

            UpdateBlend(input, deltaTime);
            UpdateJump(isGrounded, deltaTime);
        }

        public void ResetState()
        {
            _currentBlend = 0f;
            _blendVelocity = 0f;
            _airborneTime = 0f;

            if (_animator == null)
            {
                return;
            }

            _animator.SetFloat(BlendHash, 0f);
            _animator.SetBool(JumpHash, false);
        }

        private void UpdateBlend(PlayerInputState input, float deltaTime)
        {
            float moveAmount = Mathf.Clamp01(input.Move.magnitude);
            float targetBlend = 0f;

            if (moveAmount > 0.001f)
            {
                float locomotionTarget = input.RunHeld ? _runBlendValue : _walkBlendValue;
                targetBlend = locomotionTarget * moveAmount;
            }

            _currentBlend = Mathf.SmoothDamp(
                _currentBlend,
                targetBlend,
                ref _blendVelocity,
                _blendSmoothTime,
                Mathf.Infinity,
                deltaTime);

            _animator.SetFloat(BlendHash, _currentBlend);
        }

        private void UpdateJump(bool isGrounded, float deltaTime)
        {
            if (isGrounded)
            {
                _airborneTime = 0f;
                _animator.SetBool(JumpHash, false);
                return;
            }

            _airborneTime += deltaTime;
            _animator.SetBool(JumpHash, _airborneTime >= _airborneThreshold);
        }
    }
}