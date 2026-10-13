using Vector2 = UnityEngine.Vector2;

namespace CodeBase.Service.Input
{
    public class MobileInputService : InputService
    {
        public override Vector2 Axis => SimpleInputAxis();
    }
}