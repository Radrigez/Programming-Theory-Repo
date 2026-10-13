using CodeBase.Data;

namespace CodeBase.Infrastructure.Services.PersistenProgress
{
    public interface ISavedProgress : ISavedProgressReader
    {
        void UpdateProgress(PlayerProgress playerProgress); 
    }
}