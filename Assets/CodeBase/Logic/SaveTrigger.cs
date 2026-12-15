using System;
using CodeBase.Infrastructure.Services;
using CodeBase.Infrastructure.Services.PersistenProgress.SaveLoad;
using UnityEngine;

namespace CodeBase.Logic
{
    public class SaveTrigger : MonoBehaviour
    {
        public BoxCollider2D collider;
        private ISaveLoadService _saveLoadService;

        
        private void Awake()
        {
            _saveLoadService = AllServices.Container.Single<ISaveLoadService>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            _saveLoadService.SaveProgress();
            Debug.Log(message: "Save progress");
            gameObject.SetActive(value: false);
        }

        private void OnDrawGizmos()
        {
            if(!collider)
                return;
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(center: transform.position, size: Vector3.one);
        }
    }
}