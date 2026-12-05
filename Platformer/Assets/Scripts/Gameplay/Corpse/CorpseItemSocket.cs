using UnityEngine;

namespace VVK.Gameplay.Corpse
{
    public sealed class CorpseItemSocket : MonoBehaviour
    {
        [SerializeField] private Transform _socket;

        public Transform Socket => _socket != null
            ? _socket
            : transform;
    }
}