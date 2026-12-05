using UnityEngine;

namespace VVK.Gameplay.Corpse
{
    public sealed class CorpseView : MonoBehaviour
    {
        [SerializeField] private CorpseItemSocket _itemSocket;

        public Transform ItemSocket => _itemSocket != null
            ? _itemSocket.Socket
            : null;
    }
}