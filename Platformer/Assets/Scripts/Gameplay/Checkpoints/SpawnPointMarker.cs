using UnityEngine;

namespace VVK.Gameplay.Checkpoints
{
    public sealed class SpawnPointMarker : MonoBehaviour
    {
        [SerializeField] private string _spawnPointId;

        public string SpawnPointId => _spawnPointId;
    }
}