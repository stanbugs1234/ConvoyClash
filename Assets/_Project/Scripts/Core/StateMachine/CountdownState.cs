using UnityEngine;

namespace ConvoyClash.Core
{
    public class CountdownState : IState
    {
        readonly BattleContext _ctx;
        const float CountdownDuration = 3f;
        float _elapsed;

        public CountdownState(BattleContext ctx) => _ctx = ctx;

        public void OnEnter()
        {
            _elapsed = 0f;
            Debug.Log("[Battle] Countdown started");
        }

        public void OnUpdate(float deltaTime)
        {
            _elapsed += deltaTime;
            if (_elapsed >= CountdownDuration)
                _ctx.StateMachine.ChangeState(_ctx.BattleState);
        }

        public void OnExit() { }
    }
}
