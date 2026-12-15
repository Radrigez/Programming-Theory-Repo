using System;
using CodeBase.Service.Animation;
using UnityEditor.Animations;
using UnityEngine;

namespace CodeBase.Enemy
{
    public class EnemyAnimator : MonoBehaviour, IAnimationStateReader
    {
        private static readonly int Die = Animator.StringToHash(name: "Dai");
        private static readonly int Hit = Animator.StringToHash(name: "Hit");
        private static readonly int Speed = Animator.StringToHash(name: "Speed");
        private static readonly int IsMoving = Animator.StringToHash(name: "isMoving");
        private static readonly int Attack1 = Animator.StringToHash(name: "Attack_1");

        private readonly int _attack2StateHash = Animator.StringToHash(name: "Attack_2");
        private readonly int _walkStateHash = Animator.StringToHash(name: "Walk");
        private readonly int _runStateHash = Animator.StringToHash(name: "Run");
        private readonly int _idleStateHash = Animator.StringToHash(name: "Idle");

        private Animator _animator;
        private StateAnimator _state;

        public event Action<StateAnimator> StateEntered;
        public event Action<StateAnimator> StateExted;

        public StateAnimator State { get; private set; }

        private void Awake() =>
            _animator = GetComponent<Animator>();

        public void PlaYDie() => _animator.SetTrigger(Die);
        public void PlaYHit() => _animator.SetTrigger(Hit);

        public void Move(float speed)
        {
            _animator.SetBool(IsMoving, true);
            _animator.SetFloat(Speed, speed);
        }

        public void StopMoving() => _animator.SetBool(IsMoving, false);
        public void PlayAttack() => _animator.SetTrigger(Attack1);

        public void EnterState(int stateHash)
        {
            State = StateFor(stateHash);
            StateEntered?.Invoke(State);
        }

        public void ExitState(int stateHash) =>
            StateExted?.Invoke(StateFor(stateHash));

        private StateAnimator StateFor(int stateHash)
        {
            StateAnimator state;
            if (stateHash == _idleStateHash)
                state = StateAnimator.Idle;
            else if (stateHash == _walkStateHash)
                state = StateAnimator.Walk;
            else if (stateHash == _runStateHash)
                state = StateAnimator.Run;
            else if (stateHash == _attack2StateHash)
                state = StateAnimator.Attack;
            else if (stateHash == Die)
                state = StateAnimator.Died;
            else
                state = StateAnimator.Unknown;
            return state;
        }
    }
}