using UnityEngine;

namespace VVK.Gameplay.Corpse
{
    public sealed class CorpseSpawnPointMarker : MonoBehaviour
    {
        [Header("Corpse Spawn Points")]
        [SerializeField] private Transform _startSpawnPoint;
        [SerializeField] private Transform _finishSpawnPoint;

        public Transform StartSpawnPoint => _startSpawnPoint;
        public Transform FinishSpawnPoint => _finishSpawnPoint;
    }
}