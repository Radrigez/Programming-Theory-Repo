using CodeBase.CameraLogic;
using CodeBase.Infrastructure.States;
using UnityEngine;
using UnityEngine.Serialization;

namespace CodeBase.Infrastructure
{
    public class GameBootStrapper : MonoBehaviour, ICourotineRuner
    {
        private Game _game;
        
        public CortainLoading curtainPrefab;

        private void Awake()
        {
            _game = new Game(courotineRuner: this, cortain: Instantiate(original: curtainPrefab));
            _game.StateMachine.Enter<BootStrapState>();

            DontDestroyOnLoad(target: this);
        }
    }
}