using CodeBase.CameraLogic;
using CodeBase.Infrastructure.AssetManagement;
using CodeBase.Infrastructure.Factory;
using CodeBase.Infrastructure.Services.PersistenProgress;
using UnityEngine;

namespace CodeBase.Infrastructure.States
{
    public class LoadLevelState : IPayLoadState<string>
    {
        private const string InitialpointTag = "InitialPoint";
        private readonly GameStateMachine _stateMachine;
        private readonly SceneLoader _scenLoader;
        private readonly CortainLoading _curtain;
        private readonly IGameFactory _gameFactory;
        private readonly IPersistentProgressService _progressService;

        public LoadLevelState(GameStateMachine stateMachine, SceneLoader sceneLoader, CortainLoading curtain, IGameFactory gameFactory, IPersistentProgressService progressService)
        {
            _stateMachine = stateMachine;
            _scenLoader = sceneLoader;
            _curtain = curtain;
            _gameFactory = gameFactory;
            _progressService = progressService;
        }
        public void Enter(string sceneName)
        {
            _curtain.Show();
            _scenLoader.Load(sceneName: sceneName, callback: OnLoaded);
            _gameFactory.Cleanup();
        }

        public void Exit() => 
            _curtain.Hide();

        private void OnLoaded()
        {
            InitWorld();
            InformsProgressReaders();
            _stateMachine.Enter<GameLoopState>();
        }

        private void InformsProgressReaders()
        {
            foreach (ISavedProgressReader progressReader in _gameFactory.ProgressReaders)
            {
                progressReader.LoadProgress(playerProgress: _progressService.Progress);
            }
        }

        private void InitWorld()
        {
            GameObject hero = _gameFactory.CreateHero(at: GameObject.FindWithTag(tag: InitialpointTag));
            _gameFactory.CreateHud();
            FollowingHero(hero: hero);
        }

        private void FollowingHero(GameObject hero)
        {
            Camera.main.GetComponent<CameraFollow>().Follow(follow: hero);
        }
    }
}