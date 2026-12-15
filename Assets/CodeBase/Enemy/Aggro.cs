using System.Collections;
using UnityEngine;

namespace CodeBase.Enemy
{
    public class Aggro : MonoBehaviour
    {
        public TriggerObserver TriggerObserver;
        public AgentMoveToHero Follow;

        public float Cooldown;
        private Coroutine _aggroCoroutine;
        private bool _hasAggroTarget;

        private void Start()
        {
            TriggerObserver.onTriggerEnter += TriggerEnter;
            TriggerObserver.onTriggerExit += TriggerExit;
            SwichTriggerOff();
        }

        private void TriggerEnter(Collider2D obj)
        {
            if (!_hasAggroTarget)
            {
                _hasAggroTarget = true;
                StopAggroCoroutine();
                SwichTriggerOn();
            }
        }

        private void TriggerExit(Collider2D obj)
        {
            if (_hasAggroTarget)
            {
                _hasAggroTarget = false;
                _aggroCoroutine = StartCoroutine(SwichFollowAfterCooldown());
            }
        }

        private void StopAggroCoroutine()
        {
            if (_aggroCoroutine != null)
            {
                StopCoroutine(_aggroCoroutine);
                _aggroCoroutine = null;
            }
        }

        private IEnumerator SwichFollowAfterCooldown()
        {
            yield return new WaitForSeconds(Cooldown);
            SwichTriggerOff();
        }

        private void SwichTriggerOn()
        {
            Follow.enabled = true;
            Debug.Log(gameObject.name + " is on, Collider On");
        }

        private void SwichTriggerOff()
        {
            Debug.Log("Collider off");
            Follow.enabled = false;
        }
    }
}