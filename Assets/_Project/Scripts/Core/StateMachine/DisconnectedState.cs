using UnityEngine;

namespace ConvoyClash.Core
{
    public class DisconnectedState : IState
    {
        readonly BattleContext _ctx;
        const float AutoWinDelay = 10f;
        float _elapsed;

        public DisconnectedState(BattleContext ctx) => _ctx = ctx;

        public void OnEnter()
        {
            _elapsed = 0f;
            _ctx.FuelSystem.StopRegen();
            Debug.Log("[Battle] Opponent disconnected — auto-win in 10s");
        }

        public void OnUpdate(float deltaTime)
        {
            _elapsed += deltaTime;
            if (_elapsed >= AutoWinDelay)
            {
                _ctx.VictoryState.SetWinner(_ctx.LocalPlayerId);
                _ctx.StateMachine.ChangeState(_ctx.VictoryState);
            }
        }

        public void OnExit() { }
    }
}
