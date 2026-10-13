using UnityEngine;

namespace CodeBase.Service.Animation
{
    public class AnimatorStateReporter : StateMachineBehaviour
    {
        private IAnimationStateReader _stateReader;

        public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            base.OnStateEnter(animator, stateInfo, layerIndex);
            FindReadr(animator);
            _stateReader?.EnterState(stateInfo.shortNameHash);
        }

        public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            base.OnStateExit(animator, stateInfo, layerIndex);
            FindReadr(animator);
            _stateReader?.ExitState(stateInfo.shortNameHash);
        }

        private void FindReadr(Animator animator)
        {
            if(_stateReader == null)
                _stateReader = animator.gameObject.GetComponent<IAnimationStateReader>();
        }
    }
}