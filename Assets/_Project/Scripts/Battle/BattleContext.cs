using ConvoyClash.Core;

namespace ConvoyClash.Core
{
    public class BattleContext
    {
        public string LocalPlayerId;

        public StateMachine StateMachine;

        public ConnectingState ConnectingState;
        public CountdownState CountdownState;
        public BattleState BattleState;
        public OvertimeState OvertimeState;
        public VictoryState VictoryState;
        public DisconnectedState DisconnectedState;

        public ConvoyClash.Battle.FuelSystem FuelSystem;
        public ConvoyClash.Battle.CardDeploymentSystem CardDeploymentSystem;
        public ConvoyClash.Battle.WinConditionChecker WinConditionChecker;
    }
}
