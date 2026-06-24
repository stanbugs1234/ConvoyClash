namespace ConvoyClash.Networking
{
    public interface IGameCommand
    {
        string CommandType { get; }
        string PlayerId { get; }
        double Timestamp { get; }
    }
}
