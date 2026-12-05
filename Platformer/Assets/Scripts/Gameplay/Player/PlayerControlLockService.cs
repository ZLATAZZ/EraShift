using System.Collections.Generic;

namespace VVK.Gameplay.Player
{
    public sealed class PlayerControlLockService : IPlayerControlLockService
    {
        private readonly HashSet<object> _owners = new();

        public bool IsLocked => _owners.Count > 0;

        public void Lock(object owner)
        {
            if (owner == null)
            {
                return;
            }

            _owners.Add(owner);
        }

        public void Unlock(object owner)
        {
            if (owner == null)
            {
                return;
            }

            _owners.Remove(owner);
        }
    }
}