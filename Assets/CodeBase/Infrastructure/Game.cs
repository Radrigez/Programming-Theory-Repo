using CodeBase.CameraLogic;
using CodeBase.Infrastructure.Services;
using CodeBase.Infrastructure.States;

namespace CodeBase.Infrastructure
{
    public class Game
    {
        public GameStateMachine StateMachine;
        public Game(ICourotineRuner courotineRuner, CortainLoading cortain)
        {
            StateMachine = new GameStateMachine(new SceneLoader(courotineRuner), cortain, AllServices.Container);
        }

       
    }
}