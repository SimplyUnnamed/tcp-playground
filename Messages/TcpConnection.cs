using System.Net.Sockets;
using System.Text.Json;

namespace Messages;

public abstract class TcpConnection : IDisposable
{
    public Connection Connection { get; init; } = null!;
    public TcpClient Client { get; init; } = null!;
    
    public CancellationToken CancellationToken { get; init; }

    public abstract Task<bool> HandleMessageEnvelope(MessageEnvelope envelope);
    
    public bool IsDisposed { get; set; }

    public virtual Task HandleDisconnected()
    {
        return Task.CompletedTask;
    }

    public virtual Task HandleConnected()
    {
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        if (IsDisposed) return;
        Client.Dispose();
        
        IsDisposed = true;
    }

    public async Task Listen()
    {
        var stream = Client.GetStream();
        var disconnect = false;
        try
        {
            while (disconnect == false)
            {

                MessageEnvelope? message = await stream.ReadMessage(cancellationToken: CancellationToken);
                if (message == null)
                    throw new Exception("connection closed");


                disconnect = await HandleMessageEnvelope(message);
            }

            await HandleDisconnected();
        }
        finally
        {
            Dispose();
        }
    }

    private void PrintChatMessage(ChatMessage message)
    {
        Console.WriteLine($"[{message.Date:g}] {message.Name}: {message.Content}");
    }
}