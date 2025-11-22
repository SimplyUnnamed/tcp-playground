namespace Messages;

public class MessageEnvelope
{
    public string Type { get; init; } = null!;
    public object Data { get; init; } = null!;
}