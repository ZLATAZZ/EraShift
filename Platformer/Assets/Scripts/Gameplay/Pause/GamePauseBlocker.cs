using System.Collections.Generic;

namespace VVK.Gameplay.Pause
{
    public sealed class GamePauseBlocker : IGamePauseBlocker
    {
        private readonly HashSet<object> _owners = new HashSet<object>();

        public bool IsBlocked => _owners.Count > 0;

        public void Block(object owner)
        {
            if (owner == null)
            {
                return;
            }

            _owners.Add(owner);
        }

        public void Unblock(object owner)
        {
            if (owner == null)
            {
                return;
            }

            _owners.Remove(owner);
        }
    }
}