using UnityEngine;

namespace VVK.Core.Platforms
{
    public sealed class MovingPlatformSurface : MonoBehaviour
    {
        [SerializeField] private MovingPlatform _platform;

        public IMovingPlatform Platform => _platform;

        private void Awake()
        {
            if (_platform == null)
            {
                Debug.LogError($"{nameof(MovingPlatformSurface)} is missing platform reference.", this);
                enabled = false;
            }
        }
    }
}