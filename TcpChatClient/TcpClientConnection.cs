using System.Text.Json;
using System.Text.Json.Nodes;
using Messages;

namespace TcpChatClient;

public class TcpClientConnection : TcpConnection
{

    public TcpClientConnection()
    {
        
    }

    public required Func<ChatMessage, Task> OnMessageReceived { get; init; }
    
    public override async Task<bool> HandleMessageEnvelope(MessageEnvelope envelope)
    {
        var message = envelope.Type;

        switch (message)
        {
            case MessageTypes.ChatMessage:
                var chat = JsonSerializer.Deserialize<ChatMessage>(envelope.Data.ToString() ?? "");
                if (chat == null)
                {
                    break;
                }

                await OnMessageReceived(chat);
                break;
            
            case MessageTypes.DisconnectMessage:
                return true;
        }

        return false;
    }


    public async Task SendMessage(string message)
    {
        var stream = Client.GetStream();
        var chatMessage = new ChatMessage()
        {
            Content = message,
            Name = Connection.Name,
            Date = DateTime.Now,
            MessageId = Guid.NewGuid().ToString()
        };
        await stream.SendMessage(MessageTypes.ChatMessage, chatMessage);
    }
}