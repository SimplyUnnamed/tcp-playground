namespace Messages;

public class ChatMessage
{
    public string MessageId { get; init; } = null!;
    
    public string Name { get; init; } = null!;

    public DateTime Date { get; init; }

    public string Content { get; init; } = null!;
}