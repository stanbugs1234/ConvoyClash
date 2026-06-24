using UnityEngine;

namespace ConvoyClash.Core
{
    public class BattleState : IState
    {
        readonly BattleContext _ctx;
        const float BattleDuration = 180f;
        float _elapsed;

        public BattleState(BattleContext ctx) => _ctx = ctx;

        public void OnEnter()
        {
            _elapsed = 0f;
            _ctx.FuelSystem.StartRegen(FuelRegenMode.Normal);
            _ctx.CardDeploymentSystem.SetDeployEnabled(true);
            Debug.Log("[Battle] Battle started");
        }

        public void OnUpdate(float deltaTime)
        {
            _elapsed += deltaTime;
            if (_elapsed >= BattleDuration)
                _ctx.StateMachine.ChangeState(_ctx.OvertimeState);
        }

        public void OnExit()
        {
            _ctx.CardDeploymentSystem.SetDeployEnabled(false);
        }
    }
}
