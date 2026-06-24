using UnityEngine;

namespace ConvoyClash.Core
{
    public class ConnectingState : IState
    {
        readonly BattleContext _ctx;

        public ConnectingState(BattleContext ctx) => _ctx = ctx;

        public void OnEnter()
        {
            Debug.Log("[Battle] Connecting...");
        }

        public void OnUpdate(float deltaTime) { }

        public void OnExit() { }
    }
}
