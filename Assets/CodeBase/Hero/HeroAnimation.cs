using System;
using CodeBase.Service.Animation;
using Unity.VisualScripting;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Serialization;

namespace CodeBase.Hero
{
    public class HeroAnimation : MonoBehaviour, IAnimationStateReader
    {
        //[SerializeField] private CharacterController characterController;
        [SerializeField] private Rigidbody2D rig;
        [SerializeField] private Animator animator;
        
        
        private static readonly int MoveHash = Animator.StringToHash("Walking");
        private static readonly int WalkingRunHash = Animator.StringToHash("Run");
        private static readonly int ProtectHash = Animator.StringToHash("Protect");
        private static readonly int AttackHash = Animator.StringToHash("Attack");
        private static readonly int IdleHash = Animator.StringToHash("IdleSamurai");
        private static readonly int DieHash = Animator.StringToHash("Die");

        public event Action<StateAnimator> StateEntered;
        public event Action<StateAnimator> ExiteEntered;

        public StateAnimator State { get; private set; }


        public void Move(float speed)
        {
            animator.SetFloat(MoveHash, speed, 0.5f, Time.deltaTime);
        }

        public void EnterState(int stateHash)
        {
            State = ForState(stateHash);
            StateEntered?.Invoke(State);
        }

        public void ExitState(int stateHash)
        {
            ExiteEntered?.Invoke(ForState(stateHash));
        }

        public void PlayIdle() => animator.Play(IdleHash, -1);

        public void PlayWalk() => animator.SetTrigger(MoveHash);

        public void PlayAttack() => animator.SetTrigger(AttackHash);

        public void PlayProtect() => animator.SetTrigger(ProtectHash);

        public void PlayDie() => animator.SetTrigger(DieHash);

        private StateAnimator ForState(int stateHash)
        {
            StateAnimator state = StateAnimator.Idle;
            
            if(stateHash == IdleHash)
                state = StateAnimator.Idle;
            else if(stateHash == MoveHash)
                state = StateAnimator.Run;
            else if(stateHash == AttackHash)
                state = StateAnimator.Attack;
            else if(stateHash == ProtectHash)
                state = StateAnimator.Protect;
            else if (stateHash == DieHash)
                state = StateAnimator.Died;
            
            return state;

        }
    }
}