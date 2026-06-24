using UnityEngine;
using ConvoyClash.Core;

namespace ConvoyClash.Battle
{
    public class BattleController : MonoBehaviour
    {
        [SerializeField] FuelSystem _fuelSystem;
        [SerializeField] CardDeploymentSystem _cardDeploymentSystem;
        [SerializeField] WinConditionChecker _winConditionChecker;

        BattleContext _ctx;

        void Awake()
        {
            _ctx = new BattleContext
            {
                LocalPlayerId = "local",
                StateMachine = new StateMachine(),
                FuelSystem = _fuelSystem,
                CardDeploymentSystem = _cardDeploymentSystem,
                WinConditionChecker = _winConditionChecker,
            };

            _ctx.ConnectingState = new ConnectingState(_ctx);
            _ctx.CountdownState = new CountdownState(_ctx);
            _ctx.BattleState = new BattleState(_ctx);
            _ctx.OvertimeState = new OvertimeState(_ctx);
            _ctx.VictoryState = new VictoryState(_ctx);
            _ctx.DisconnectedState = new DisconnectedState(_ctx);

            _winConditionChecker.Initialize(_ctx);

            ServiceLocator.Register(_ctx);
        }

        void Start()
        {
            _ctx.StateMachine.ChangeState(_ctx.ConnectingState);
        }

        void Update()
        {
            _ctx.StateMachine.Tick(Time.deltaTime);
        }

        void OnDestroy()
        {
            ServiceLocator.Unregister<BattleContext>();
        }

        public void OnOpponentConnected()
        {
            _ctx.StateMachine.ChangeState(_ctx.CountdownState);
        }

        public void OnOpponentDisconnected()
        {
            _ctx.StateMachine.ChangeState(_ctx.DisconnectedState);
        }

        public void OnCommandHQDestroyed(string winnerPlayerId)
        {
            _ctx.VictoryState.SetWinner(winnerPlayerId);
            _ctx.StateMachine.ChangeState(_ctx.VictoryState);
        }
    }
}
