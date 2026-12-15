using UnityEngine;

namespace CodeBase.Infrastructure.AssetManagement
{
    public class AssetProviderProvider : IAssetsProvider
    {
        public GameObject Instantiate(string path, Vector3 at)
        {
            var prefab = Resources.Load<GameObject>(path: path);
            return Object.Instantiate(original: prefab, position: at, rotation: Quaternion.identity);
        }

        public GameObject Instantiate(string path)
        {
            var prefab = Resources.Load<GameObject>(path: path);
            return Object.Instantiate(original: prefab);
        }
    }
}