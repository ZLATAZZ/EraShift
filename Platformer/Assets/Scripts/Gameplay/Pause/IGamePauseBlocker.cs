namespace VVK.Gameplay.Pause
{
    public interface IGamePauseBlocker
    {
        bool IsBlocked { get; }

        void Block(object owner);
        void Unblock(object owner);
    }
}