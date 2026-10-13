using CodeBase.Data;

namespace CodeBase.Infrastructure.Services.PersistenProgress
{
    public class PersistentProgressService : IPersistentProgressService
    {
        public PlayerProgress Progress { get; set; }
    }
}