using UnityEngine;

namespace VVK.Gameplay.Player
{
    [CreateAssetMenu(
        fileName = "FirstPersonMovementSettings",
        menuName = "VVK/Player/First Person Movement Settings")]
    public sealed class FirstPersonMovementSettings : ScriptableObject
    {
        [Header("Movement")]
        [SerializeField, Min(0f)] private float _walkSpeed = 5f;
        [SerializeField, Min(0f)] private float _runSpeed = 8f;
        [SerializeField, Range(0f, 1f)] private float _airControlMultiplier = 0.7f;

        [Header("Jumping")]
        [SerializeField, Min(0f)] private float _jumpHeight = 1.6f;
        [SerializeField] private float _gravity = -20f;
        [SerializeField] private float _groundedVerticalVelocity = -2f;
        [SerializeField, Min(0)] private int _doubleJumpCount = 1;

        [Header("Look")]
        [SerializeField, Min(0f)] private float _mouseSensitivity = 0.12f;
        [SerializeField, Range(1f, 89f)] private float _maxPitch = 85f;

        public float WalkSpeed => _walkSpeed;
        public float RunSpeed => _runSpeed;
        public float AirControlMultiplier => _airControlMultiplier;

        public float JumpHeight => _jumpHeight;
        public float Gravity => _gravity;
        public float GroundedVerticalVelocity => _groundedVerticalVelocity;
        public int DoubleJumpCount => _doubleJumpCount;

        public float MouseSensitivity => _mouseSensitivity;
        public float MaxPitch => _maxPitch;
    }
}