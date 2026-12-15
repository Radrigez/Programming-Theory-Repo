using UnityEngine;

namespace CodeBase.Service.Animation
{
    public class AnimatorStateReporter : StateMachineBehaviour
    {
        private IAnimationStateReader _stateReader;

        public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            base.OnStateEnter(animator: animator, stateInfo: stateInfo, layerIndex: layerIndex);
            FindReadr(animator: animator);
            _stateReader?.EnterState(stateHash: stateInfo.shortNameHash);
        }

        public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            base.OnStateExit(animator: animator, stateInfo: stateInfo, layerIndex: layerIndex);
            FindReadr(animator: animator);
            _stateReader?.ExitState(stateHash: stateInfo.shortNameHash);
        }

        private void FindReadr(Animator animator)
        {
            if(_stateReader == null)
                _stateReader = animator.gameObject.GetComponent<IAnimationStateReader>();
        }
    }
}