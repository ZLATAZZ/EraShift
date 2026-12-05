namespace VVK.Core.Progress
{
    public interface IGameProgressStorage
    {
        GameProgressData Load();
        void Save(GameProgressData data);
        void Delete();
    }
}