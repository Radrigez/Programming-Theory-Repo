using System;
using CodeBase.Data;
using CodeBase.Infrastructure.Services.PersistenProgress;
using CodeBase.Infrastructure.Services.PersistenProgress.SaveLoad;

namespace CodeBase.Infrastructure.States
{
    public class LoadProgressState : IState
    {
        private readonly GameStateMachine _gameStateMachine;
        private readonly IPersistentProgressService _progressService;
        private readonly ISaveLoadService _saveLoadServise;

        public LoadProgressState(GameStateMachine gameStateMachine, IPersistentProgressService progressService, ISaveLoadService saveLoadServise)
        {
            _gameStateMachine = gameStateMachine;
            _progressService = progressService;
            _saveLoadServise = saveLoadServise;
        }

        public void Enter()
        {
            LoadProgressOrInitNew();
            _gameStateMachine.Enter<LoadLevelState, string>(payLoad: _progressService.Progress.WorldDate.PositionOnLevel.Level);
        }

        public void Exit()
        {
        }
 
        private void LoadProgressOrInitNew() => 
            _progressService.Progress =
                _saveLoadServise.LoadProgress() 
                ?? NewProgress();

        private PlayerProgress NewProgress() => 
            new (initialLevel: "Main");
    }
}