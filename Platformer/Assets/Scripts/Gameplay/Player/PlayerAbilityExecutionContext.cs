using UnityEngine;
using VVK.Gameplay.Input;

namespace VVK.Gameplay.Player
{
    public readonly struct PlayerAbilityExecutionContext
    {
        public PlayerAbilityExecutionContext(
            PlayerInputState input,
            PlayerMovementMotor motor,
            Transform viewTransform,
            bool isGrounded,
            float deltaTime)
        {
            Input = input;
            Motor = motor;
            ViewTransform = viewTransform;
            IsGrounded = isGrounded;
            DeltaTime = deltaTime;
        }

        public PlayerInputState Input { get; }
        public PlayerMovementMotor Motor { get; }
        public Transform ViewTransform { get; }
        public bool IsGrounded { get; }
        public float DeltaTime { get; }

        public Transform PlayerTransform => Motor.transform;
    }
}