namespace VVK.Gameplay.Player
{
	public interface IPlayerControlLockService
	{
		bool IsLocked { get; }

		void Lock(object owner);
		void Unlock(object owner);
	}
}