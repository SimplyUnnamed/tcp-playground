using Messages;

namespace TcpChatClient;

public class ChatMessageRecieved
{
    public required ChatMessage Message { get; init; } = null!;
    
    public required DateTime RecievedAt = DateTime.Now;
}