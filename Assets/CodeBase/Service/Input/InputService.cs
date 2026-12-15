using UnityEngine;

namespace CodeBase.Service.Input
{
    public abstract class InputService : IInputService
    {
        private const string Horizontal = "Horizontal";
        private const string Vertical = "Vertical";
        private const string Button = "Fire";

        public abstract Vector2 Axis { get; }

        public bool IsAttackButtonUp() =>
            SimpleInput.GetButtonUp(button: Button);

        protected static Vector2 SimpleInputAxis() =>
            new Vector2(x: SimpleInput.GetAxis(axis: Horizontal), y: SimpleInput.GetAxis(axis: Vertical));
    }
}