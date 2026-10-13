using CodeBase.Data;

namespace CodeBase.Infrastructure.Services.PersistenProgress
{
    public interface ISavedProgressReader
    {
        void LoadProgress(PlayerProgress playerProgress);
    }
}