using CodeBase.Data;

namespace CodeBase.Infrastructure.Services.PersistenProgress
{
    public interface IPersistentProgressService : IService
    {
        PlayerProgress Progress { get; set; }
    }
}