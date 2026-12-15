using UnityEngine;

namespace CodeBase.Infrastructure
{
    public class GameRunner : MonoBehaviour
    {
        public GameBootStrapper gameBootstrapPrefab;

        private void Awake()
        {
            var bootStrapper = FindObjectOfType<GameBootStrapper>();
            if (bootStrapper == null)
                Instantiate(original: gameBootstrapPrefab);
        }
    }
}