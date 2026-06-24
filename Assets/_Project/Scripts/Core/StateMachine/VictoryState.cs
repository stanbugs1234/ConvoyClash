using UnityEngine;

namespace ConvoyClash.Core
{
    public class VictoryState : IState
    {
        readonly BattleContext _ctx;
        public string WinnerPlayerId { get; private set; }

        public VictoryState(BattleContext ctx) => _ctx = ctx;

        public void SetWinner(string playerId) => WinnerPlayerId = playerId;

        public void OnEnter()
        {
            Debug.Log($"[Battle] Victory! Winner: {WinnerPlayerId}");
            _ctx.FuelSystem.StopRegen();
            _ctx.CardDeploymentSystem.SetDeployEnabled(false);
        }

        public void OnUpdate(float deltaTime) { }

        public void OnExit() { }
    }
}
