using UnityEngine;

namespace VVK.Gameplay.Player
{
    public readonly struct TeleportAimResult
    {
        public TeleportAimResult(
            bool isValid,
            Vector3 lineStartPosition,
            Vector3 targetPosition,
            Vector3 desiredPosition)
        {
            IsValid = isValid;
            LineStartPosition = lineStartPosition;
            TargetPosition = targetPosition;
            DesiredPosition = desiredPosition;
        }

        public bool IsValid { get; }
        public Vector3 LineStartPosition { get; }
        public Vector3 TargetPosition { get; }
        public Vector3 DesiredPosition { get; }

        public static TeleportAimResult Invalid(Vector3 lineStartPosition, Vector3 targetPosition)
        {
            return new TeleportAimResult(
                false,
                lineStartPosition,
                targetPosition,
                targetPosition);
        }
    }
}