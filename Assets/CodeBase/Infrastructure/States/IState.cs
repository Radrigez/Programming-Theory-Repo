namespace CodeBase.Infrastructure.States
{
    public interface IState : IExitebleState
    {
        void Enter();
    }

    public interface IPayLoadState<TPayload> : IExitebleState
    {
        void Enter(TPayload payload);
    }

    public interface IExitebleState
    {
        void Exit();
    }
}