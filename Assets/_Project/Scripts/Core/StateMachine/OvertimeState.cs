using UnityEngine;

namespace ConvoyClash.Core
{
    public class OvertimeState : IState
    {
        readonly BattleContext _ctx;
        const float OvertimeDuration = 60f;
        float _elapsed;

        public OvertimeState(BattleContext ctx) => _ctx = ctx;

        public void OnEnter()
        {
            _elapsed = 0f;
            _ctx.FuelSystem.StartRegen(FuelRegenMode.Overtime);
            _ctx.CardDeploymentSystem.SetDeployEnabled(true);
            Debug.Log("[Battle] Overtime!");
        }

        public void OnUpdate(float deltaTime)
        {
            _elapsed += deltaTime;
            if (_elapsed >= OvertimeDuration)
                _ctx.WinConditionChecker.ResolveByTowerCount();
        }

        public void OnExit() { }
    }
}
