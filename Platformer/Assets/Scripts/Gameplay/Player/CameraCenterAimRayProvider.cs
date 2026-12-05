using UnityEngine;

namespace VVK.Gameplay.Player
{
    public sealed class CameraCenterAimRayProvider : MonoBehaviour, IAimRayProvider
    {
        [Header("References")]
        [SerializeField] private Camera _camera;

        private void Awake()
        {
            if (_camera == null)
            {
                Debug.LogError($"{nameof(CameraCenterAimRayProvider)} is missing camera reference.", this);
                enabled = false;
            }
        }

        public Ray GetAimRay()
        {
            return _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        }
    }
}