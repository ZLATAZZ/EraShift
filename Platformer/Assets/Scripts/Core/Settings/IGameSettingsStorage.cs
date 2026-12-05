namespace VVK.Core.Settings
{
    public interface IGameSettingsStorage
    {
        GameSettingsData Load();
        void Save(GameSettingsData data);
        void Delete();
    }
}