using CodeBase.Data;
using CodeBase.Infrastructure.Factory;
using UnityEngine;

namespace CodeBase.Infrastructure.Services.PersistenProgress.SaveLoad
{
    public class SaveLoadService : ISaveLoadService
    {
        private readonly IGameFactory _gameFactory;
        private readonly IPersistentProgressService _progressService;

        public SaveLoadService(IPersistentProgressService persistentProgressService,IGameFactory gameFactory)
        {
            _gameFactory = gameFactory;
            _progressService = persistentProgressService;
        }
        private const string ProgressKey = "Progress";

        public void SaveProgress()
        {
            foreach (ISavedProgress progressWriter in _gameFactory.ProgressWriters)
                progressWriter.UpdateProgress(playerProgress: _progressService.Progress);
            
            PlayerPrefs.SetString(key: ProgressKey, value: _progressService.Progress.ToJson());
        }

        public PlayerProgress LoadProgress() => 
            PlayerPrefs.GetString(key: ProgressKey)?
                .ToDeserialized<PlayerProgress>();
    }
}