using System.Collections.Concurrent;
using Messages;

namespace TcpChatClient;

public class ChatDisplay
{
    public ConcurrentBag<ChatMessage> Messages { get; } = new ();
    
    

}