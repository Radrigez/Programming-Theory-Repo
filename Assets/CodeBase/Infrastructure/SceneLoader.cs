using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CodeBase.Infrastructure
{
    public class SceneLoader
    {
        private readonly ICourotineRuner _coroutineRunner;

        public SceneLoader(ICourotineRuner coroutineRunner) => 
            _coroutineRunner = coroutineRunner;

        public void Load(string sceneName, Action callback) => 
            _coroutineRunner.StartCoroutine(enumerator: LoadScene(sceneName: sceneName, callback: callback));

        private IEnumerator LoadScene(string sceneName, Action callback = null)
        {
            if(SceneManager.GetActiveScene().name == sceneName)
            {
                callback?.Invoke();
                yield break;
            }
            
            AsyncOperation waitNextScene = SceneManager.LoadSceneAsync(sceneName: sceneName, mode: LoadSceneMode.Single);
            
            while (!waitNextScene.isDone)
                yield return null;
            
            callback?.Invoke();
        }
    }
}