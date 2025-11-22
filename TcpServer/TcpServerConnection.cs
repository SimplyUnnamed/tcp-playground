using System.Text.Json;
using Messages;

namespace TcpServer;

public class TcpServerConnection : TcpConnection
{
    public TcpServer Server { get; init; } = null!;
    
    public override Task<bool> HandleMessageEnvelope(MessageEnvelope envelope)
    {
        var type = envelope.Type;
        switch (type)
        {
            case MessageTypes.ChatMessage:
                var chat = JsonSerializer.Deserialize<ChatMessage>(envelope.Data.ToString() ?? "");
                if (chat == null)
                    break;
                PrintChatMessage(chat);
                _ = Server.Broadcast(envelope);
                break;
            case MessageTypes.DisconnectMessage:
                return Task.FromResult(true);
                break;
        }

        return Task.FromResult(false);
    }

    public override async Task HandleDisconnected()
    {
        await Server.DisconnectClient(Connection.Id);
        Console.WriteLine($"Client disconnected {Connection.Id}");
    }
    
    private void PrintChatMessage(ChatMessage message)
    {
        Console.WriteLine($"[{message.Date:g}] {message.Name}: {message.Content}");
    }
}