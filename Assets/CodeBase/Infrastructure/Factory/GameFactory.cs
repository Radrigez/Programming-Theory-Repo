using System;
using System.Collections.Generic;
using System.Threading;
using CodeBase.Infrastructure.AssetManagement;
using CodeBase.Infrastructure.Services.PersistenProgress;
using Unity.VisualScripting;
using UnityEngine;

namespace CodeBase.Infrastructure.Factory
{
    public class GameFactory : IGameFactory
    {
        private readonly IAssetsProvider _assets;

        public List<ISavedProgressReader> ProgressReaders { get; } = new List<ISavedProgressReader>();
        public List<ISavedProgress> ProgressWriters { get; } = new List<ISavedProgress>();
        public GameObject HeroGameObject { get; set; }
        public event Action HeroCreated;


        public GameFactory(IAssetsProvider assets)
        {
            _assets = assets;
        }

        public GameObject CreateHero(GameObject at)
        {
            HeroGameObject = InstantiateRegistered(prefabPath: AssetPath.HeroPath, at: at.transform.position);
            HeroCreated?.Invoke();
            return HeroGameObject;
        }

        public void CreateHud() =>
            InstantiateRegistered(prefabPath: AssetPath.HudPath);

        public void Cleanup()
        {
            ProgressReaders.Clear();
            ProgressWriters.Clear();
        }

        private GameObject InstantiateRegistered(string prefabPath, Vector3 at)
        {
            GameObject gameObject = _assets.Instantiate(path: prefabPath, at: at);
            RegisterProgressWatchers(gameObject: gameObject);
            return gameObject;
        }

        private GameObject InstantiateRegistered(string prefabPath)
        {
            GameObject gameObject = _assets.Instantiate(path: prefabPath);
            RegisterProgressWatchers(gameObject: gameObject);
            return gameObject;
        }

        private void Register(ISavedProgressReader progressReaders)
        {
            if (progressReaders is ISavedProgress progressWriter)
            {
                ProgressWriters.Add(item: progressWriter);
                ProgressReaders.Add(item: progressReaders);
            }
        }

        private void RegisterProgressWatchers(GameObject gameObject)
        {
            foreach (ISavedProgressReader progressReader in gameObject.GetComponentsInChildren<ISavedProgressReader>())
                Register(progressReaders: progressReader);
        }
    }
}