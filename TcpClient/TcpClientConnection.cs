using System.Text.Json;
using Messages;

namespace TcpClient;

public class TcpClientConnection : IDisposable
{
    public required Connection Connection { get; init; }
    public required System.Net.Sockets.TcpClient Client { get; init; }
    
    public required CancellationTokenSource TokenSource { get; init; }
    
    public required Func<ChatMessage, Task> MessageReceived { get; init; }
    
    public required Action Disconnect { get; init; }

    public async Task Listen()
    {
        var stream = Client.GetStream();
        var disconnected = false;

        try
        {
            while (!disconnected)
            {
                var message = await stream.ReadMessage(TokenSource.Token);
                if (message == null)
                    throw new Exception("Connection Closed");

                var type = message.Type;
                switch (type)
                {
                    case MessageTypes.ChatMessage:
                        var chat = JsonSerializer.Deserialize<ChatMessage>(message.Data.ToString() ?? "");
                        if (chat == null)
                            continue;
                        await MessageReceived(chat);
                        break;

                    case MessageTypes.DisconnectMessage:
                        disconnected = true;
                        break;

                }
            }
        }
        finally
        {
            Dispose();
        }
    }
    
    public void Dispose()
    {
        Client.Dispose();
        Disconnect();
    }
}