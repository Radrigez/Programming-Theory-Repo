using CodeBase.CameraLogic;
using CodeBase.Infrastructure.AssetManagement;
using CodeBase.Infrastructure.Factory;
using CodeBase.Infrastructure.Services;
using CodeBase.Infrastructure.Services.PersistenProgress;
using CodeBase.Infrastructure.Services.PersistenProgress.SaveLoad;
using CodeBase.Service.Input;
using Unity.Collections;
using UnityEngine;

namespace CodeBase.Infrastructure.States
{
    public class BootStrapState : IState
    {
        private const string Initial = "Initial";
        private readonly GameStateMachine _stateMachine;
        private readonly SceneLoader _sceneLoader;
        private readonly CortainLoading _cortain;
        private readonly AllServices _services;

        public BootStrapState(GameStateMachine gameStateMachine, SceneLoader sceneLoader, CortainLoading cortain,AllServices services)
        {
            _stateMachine = gameStateMachine;
            _sceneLoader = sceneLoader;
            _services = services;
            _cortain = cortain;

            RegisterServices();
        }
        public void Enter()
        {
            _sceneLoader.Load(sceneName: Initial, callback: EnterLoadLevel);
        }

        public void Exit()
        {
        }

        private void EnterLoadLevel()
        {
         _stateMachine.Enter<LoadProgressState>();   
        }

        private void RegisterServices()
        {
            _services.RegisterSingle<IInputService>(implementation: InputService());
            _services.RegisterSingle<IAssetsProvider>(implementation: new AssetProviderProvider());
            _services.RegisterSingle<IPersistentProgressService>(implementation: new PersistentProgressService());
            _services.RegisterSingle<IGameFactory>(implementation: new GameFactory(assets: _services.Single<IAssetsProvider>()));
            _services.RegisterSingle<ISaveLoadService>(implementation: new SaveLoadService(persistentProgressService: _services.Single<IPersistentProgressService>(), gameFactory: _services.Single<IGameFactory>()));
        }

        private static IInputService InputService()
        {
            if (Application.isEditor)
                return  new StandaloneInputService();
            else
                return new MobileInputService();
        }
    }
}