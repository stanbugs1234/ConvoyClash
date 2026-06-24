using UnityEngine;
using ConvoyClash.Core;
using ConvoyClash.Towers;

namespace ConvoyClash.Battle
{
    public class WinConditionChecker : MonoBehaviour
    {
        [SerializeField] CommandHQ _hqPlayer1;
        [SerializeField] CommandHQ _hqPlayer2;
        [SerializeField] GuardPost[] _guardPostsPlayer1;
        [SerializeField] GuardPost[] _guardPostsPlayer2;

        BattleContext _ctx;

        public void Initialize(BattleContext ctx) => _ctx = ctx;

        public void CheckAfterTowerDamage()
        {
            if (!_hqPlayer1.IsAlive)
            {
                TriggerVictory("player2");
                return;
            }
            if (!_hqPlayer2.IsAlive)
            {
                TriggerVictory("player1");
            }
        }

        public void ResolveByTowerCount()
        {
            int p1Destroyed = CountDestroyed(_guardPostsPlayer1);
            int p2Destroyed = CountDestroyed(_guardPostsPlayer2);

            if (p2Destroyed > p1Destroyed)
                TriggerVictory("player1");
            else if (p1Destroyed > p2Destroyed)
                TriggerVictory("player2");
            else
                TriggerVictory("draw");
        }

        void TriggerVictory(string winnerId)
        {
            if (_ctx?.StateMachine.Current is VictoryState) return;
            _ctx.VictoryState.SetWinner(winnerId);
            _ctx.StateMachine.ChangeState(_ctx.VictoryState);
        }

        int CountDestroyed(GuardPost[] posts)
        {
            int count = 0;
            foreach (var p in posts)
                if (!p.IsAlive) count++;
            return count;
        }
    }
}
