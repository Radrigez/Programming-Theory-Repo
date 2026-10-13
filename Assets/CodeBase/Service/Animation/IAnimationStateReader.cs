using UnityEditor.Animations;

namespace CodeBase.Service.Animation
{
    public interface IAnimationStateReader
    {
        void EnterState(int stateHash);
        void ExitState(int stateHash);
        StateAnimator State { get; }
    }
}