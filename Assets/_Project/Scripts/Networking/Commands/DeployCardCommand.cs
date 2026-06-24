using UnityEngine;

namespace ConvoyClash.Networking
{
    [System.Serializable]
    public class DeployCardCommand : IGameCommand
    {
        public string CommandType => "DeployCard";
        public string PlayerId { get; set; }
        public double Timestamp { get; set; }

        public string CardId;
        public Vector3 Position;
        public int LaneIndex;
    }
}
