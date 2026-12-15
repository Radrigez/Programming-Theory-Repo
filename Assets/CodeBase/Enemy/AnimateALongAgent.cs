using UnityEngine;
using UnityEngine.AI;

namespace CodeBase.Enemy
{
    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(EnemyAnimator))]
    public class AnimateALongAgent : MonoBehaviour
    {
        private const float MinimalVelocity = 0.1f;
    
        public NavMeshAgent agent;
        public EnemyAnimator animator;

        private void FixedUpdate()
        {
            if(ShoulMove()) 
                animator.Move(agent.velocity.magnitude);
            else
                animator.StopMoving();
        }

        private bool ShoulMove() =>
            agent.velocity.magnitude > MinimalVelocity && agent.remainingDistance > agent.radius;
    
    }
}