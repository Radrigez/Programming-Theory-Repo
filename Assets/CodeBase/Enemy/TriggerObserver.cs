using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

namespace CodeBase.Enemy
{
    [RequireComponent(typeof(Collider2D))]
    public class TriggerObserver : MonoBehaviour
    {
        public event Action<Collider2D> onTriggerEnter;
        public event Action<Collider2D> onTriggerExit;

        private void OnTriggerEnter2D(Collider2D other) =>
            onTriggerEnter?.Invoke(other);

        private void OnTriggerExit2D(Collider2D other) =>
            onTriggerExit?.Invoke(other);
    }
}