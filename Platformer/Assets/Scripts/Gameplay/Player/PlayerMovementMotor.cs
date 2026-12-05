using UnityEngine;

namespace VVK.Gameplay.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMovementMotor : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CharacterController _controller;

        [Header("External Velocity Drag")]
        [SerializeField, Min(0f)] private float _groundedPlanarDrag = 30f;
        [SerializeField, Min(0f)] private float _airPlanarDrag = 8f;

        private Vector3 _externalPlanarVelocity;
        private float _gravityMultiplier = 1f;

        public CharacterController Controller => _controller;
        public bool IsGrounded => _controller != null && _controller.isGrounded;
        public float VerticalVelocity { get; private set; }

        private void Awake()
        {
            if (_controller == null)
            {
                Debug.LogError($"{nameof(PlayerMovementMotor)} is missing CharacterController.", this);
                enabled = false;
            }
        }

        public void BeginFrame()
        {
            _gravityMultiplier = 1f;
        }

        public void SetGravityMultiplier(float multiplier)
        {
            _gravityMultiplier = Mathf.Min(_gravityMultiplier, Mathf.Max(0f, multiplier));
        }

        public void SetVerticalVelocity(float value)
        {
            VerticalVelocity = value;
        }

        public void AddVerticalVelocity(float value)
        {
            VerticalVelocity += value;
        }

        public void SetPlanarVelocity(Vector3 velocity)
        {
            _externalPlanarVelocity = Vector3.ProjectOnPlane(velocity, Vector3.up);
        }

        public void AddPlanarImpulse(Vector3 impulse)
        {
            _externalPlanarVelocity += Vector3.ProjectOnPlane(impulse, Vector3.up);
        }

        public void ApplyGravity(float gravity, float deltaTime)
        {
            VerticalVelocity += gravity * _gravityMultiplier * deltaTime;
        }

        public void Move(Vector3 basePlanarVelocity, float deltaTime)
        {
            if (_controller == null || !_controller.enabled)
            {
                return;
            }

            Vector3 totalPlanarVelocity = basePlanarVelocity + _externalPlanarVelocity;
            Vector3 velocity = totalPlanarVelocity + Vector3.up * VerticalVelocity;

            _controller.Move(velocity * deltaTime);
        }

        public void DecayPlanarVelocity(float deltaTime)
        {
            float drag = IsGrounded ? _groundedPlanarDrag : _airPlanarDrag;
            _externalPlanarVelocity = Vector3.MoveTowards(
                _externalPlanarVelocity,
                Vector3.zero,
                drag * deltaTime);
        }

        public void Teleport(Vector3 worldPosition)
        {
            if (_controller == null)
            {
                transform.position = worldPosition;
                return;
            }

            bool wasEnabled = _controller.enabled;

            if (wasEnabled)
            {
                _controller.enabled = false;
            }

            transform.position = worldPosition;

            if (wasEnabled)
            {
                _controller.enabled = true;
            }
        }

        public void ResetMotion()
        {
            _externalPlanarVelocity = Vector3.zero;
            VerticalVelocity = 0f;
            _gravityMultiplier = 1f;
        }
    }
}