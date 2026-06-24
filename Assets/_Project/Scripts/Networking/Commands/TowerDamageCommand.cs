namespace ConvoyClash.Networking
{
    [System.Serializable]
    public class TowerDamageCommand : IGameCommand
    {
        public string CommandType => "TowerDamage";
        public string PlayerId { get; set; }
        public double Timestamp { get; set; }

        public string TowerId;
        public float Damage;
        public float ResultingHP;
    }
}
