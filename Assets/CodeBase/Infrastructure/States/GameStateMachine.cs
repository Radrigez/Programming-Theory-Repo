using System;
using System.Collections.Generic;
using CodeBase.CameraLogic;
using CodeBase.Infrastructure.AssetManagement;
using CodeBase.Infrastructure.Factory;
using CodeBase.Infrastructure.Services;
using CodeBase.Infrastructure.Services.PersistenProgress;
using CodeBase.Infrastructure.Services.PersistenProgress.SaveLoad;

namespace CodeBase.Infrastructure.States
{
    public class GameStateMachine
    {
        private readonly Dictionary<Type, IExitebleState> _states;
        private IExitebleState _activeState;
        private AllServices _services;

        public GameStateMachine(SceneLoader sceneLoader, CortainLoading curtain, AllServices services)
        {
            _states = new Dictionary<Type, IExitebleState>()
            {
                [key: typeof(BootStrapState)] = new BootStrapState(gameStateMachine: this, sceneLoader: sceneLoader, cortain: curtain, services: services),
                [key: typeof(LoadLevelState)] = new LoadLevelState(stateMachine: this, sceneLoader: sceneLoader, curtain: curtain, gameFactory: services.Single<IGameFactory>(), progressService: services.Single<IPersistentProgressService>()),
                [key: typeof(LoadProgressState)] = new LoadProgressState(gameStateMachine: this, progressService: services.Single<IPersistentProgressService>(), saveLoadServise: services.Single<ISaveLoadService>()),
                [key: typeof(GameLoopState)] = new GameLoopState(stateMachine: this),
            };
        }

        public void Enter<TState>() where TState : class, IState
        {
            IState state = ChangeState<TState>();
            state.Enter();
        }

        public void Enter<TState, TPayLoad>(TPayLoad payLoad) where TState : class, IPayLoadState<TPayLoad>
        {
            TState state = ChangeState<TState>();
            state.Enter(payload: payLoad);
        }

        private TState ChangeState<TState>() where TState : class, IExitebleState
        {
            _activeState?.Exit();
            TState state = GetState<TState>();
            _activeState = state;
            return state;
        }

        private TState GetState<TState>() where TState : class, IExitebleState =>
            _states[key: typeof(TState)] as TState;
    }
}