using System.Collections.Generic;

namespace ConvoyClash.Networking
{
    [System.Serializable]
    public class GameState
    {
        public float Player1Fuel;
        public float Player2Fuel;
        public float BattleTimeRemaining;
        public List<UnitState> Units = new();
        public List<TowerState> Towers = new();
    }

    [System.Serializable]
    public class UnitState
    {
        public string UnitId;
        public string OwnerId;
        public string CardId;
        public float PosX, PosY, PosZ;
        public float HP;
    }

    [System.Serializable]
    public class TowerState
    {
        public string TowerId;
        public string OwnerId;
        public float HP;
    }
}
