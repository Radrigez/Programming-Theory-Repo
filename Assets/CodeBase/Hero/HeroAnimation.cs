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
        
        
        private static readonly int MoveHash = Animator.StringToHash(name: "Walking");
        private static readonly int WalkingRunHash = Animator.StringToHash(name: "Run");
        private static readonly int ProtectHash = Animator.StringToHash(name: "Protect");
        private static readonly int AttackHash = Animator.StringToHash(name: "Attack");
        private static readonly int IdleHash = Animator.StringToHash(name: "IdleSamurai");
        private static readonly int DieHash = Animator.StringToHash(name: "Die");

        public event Action<StateAnimator> StateEntered;
        public event Action<StateAnimator> ExiteEntered;

        public StateAnimator State { get; private set; }


        public void Move(float speed)
        {
            animator.SetFloat(id: MoveHash, value: speed, dampTime: 0.5f, deltaTime: Time.deltaTime);
        }

        public void EnterState(int stateHash)
        {
            State = ForState(stateHash: stateHash);
            StateEntered?.Invoke(obj: State);
        }

        public void ExitState(int stateHash)
        {
            ExiteEntered?.Invoke(obj: ForState(stateHash: stateHash));
        }

        public void PlayIdle() => animator.Play(stateNameHash: IdleHash, layer: -1);

        public void PlayWalk() => animator.SetTrigger(id: MoveHash);

        public void PlayAttack() => animator.SetTrigger(id: AttackHash);

        public void PlayProtect() => animator.SetTrigger(id: ProtectHash);

        public void PlayDie() => animator.SetTrigger(id: DieHash);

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