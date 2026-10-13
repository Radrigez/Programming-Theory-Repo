using CodeBase.Data;

namespace CodeBase.Infrastructure.Services.PersistenProgress.SaveLoad
{
    public interface ISaveLoadService : IService
    {
        void SaveProgress();
        PlayerProgress LoadProgress();
    }
}