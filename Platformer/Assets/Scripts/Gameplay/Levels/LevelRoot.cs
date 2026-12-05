using UnityEngine;
using VVK.Gameplay.Corpse;

namespace VVK.Gameplay.Levels
{
    public sealed class LevelRoot : MonoBehaviour
    {
        [Header("Player")]
        [SerializeField] private Transform _playerSpawnPoint;

        [Header("Story")]
        [SerializeField] private CorpseSpawnPointMarker _corpseSpawnPointMarker;

        [Header("Runtime")]
        [SerializeField] private Transform _runtimeObjectsRoot;

        public Transform PlayerSpawnPoint => _playerSpawnPoint;
        public CorpseSpawnPointMarker CorpseSpawnPointMarker => _corpseSpawnPointMarker;

        public Transform RuntimeObjectsRoot => _runtimeObjectsRoot != null
            ? _runtimeObjectsRoot
            : transform;

        private void Awake()
        {
            if (_playerSpawnPoint == null)
            {
                Debug.LogError($"{nameof(LevelRoot)} is missing player spawn point.", this);
            }
        }
    }
}