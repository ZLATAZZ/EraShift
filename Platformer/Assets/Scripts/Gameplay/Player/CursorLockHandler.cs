using UnityEngine;

namespace VVK.Gameplay.Player
{
    public sealed class CursorLockHandler : MonoBehaviour
    {
        [SerializeField] private bool _lockOnEnable = true;

        private void OnEnable()
        {
            if (_lockOnEnable)
            {
                ApplyLockedState();
            }
        }

        private void OnDisable()
        {
            ApplyUnlockedState();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!enabled)
            {
                return;
            }

            if (hasFocus && _lockOnEnable)
            {
                ApplyLockedState();
                return;
            }

            ApplyUnlockedState();
        }

        private static void ApplyLockedState()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private static void ApplyUnlockedState()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}