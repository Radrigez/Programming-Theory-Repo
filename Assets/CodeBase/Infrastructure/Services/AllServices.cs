using CodeBase.Infrastructure.AssetManagement;
using CodeBase.Infrastructure.Factory;

namespace CodeBase.Infrastructure.Services
{
    public class AllServices
    {
        private static AllServices _instance;

        public static AllServices Container => _instance ??= new AllServices();
        public void RegisterSingle<TService>(TService implementation) where TService : IService => 
            Implimentation<TService>.ServiceInstans = implementation;

        public TService Single<TService>() where TService : IService => 
            Implimentation<TService>.ServiceInstans;

        private static class Implimentation<Tservice> where Tservice : IService
        {
            public static Tservice ServiceInstans;
        }
    }
}