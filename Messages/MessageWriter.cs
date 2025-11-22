using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace Messages;

public static class MessageWriter
{
    public const int MaxMessageSize = 1024 * 1024 * 4; // 4MB

    public static async Task SendMessage(this NetworkStream stream, string type, object payload, CancellationToken cancellationToken = default)
    {
        var message = new MessageEnvelope()
        {
            Type = type,
            Data = payload,
        };

        string json = JsonSerializer.Serialize(message);
        byte[] body = Encoding.UTF8.GetBytes(json);

        if (body.Length <= 0)
            throw new Exception("Cannot send an empty message");

        if (body.Length > MaxMessageSize)
            throw new Exception("Message is too large");
        
        byte[] lengthPrefix = BitConverter.GetBytes(body.Length);
        if(BitConverter.IsLittleEndian)
            Array.Reverse(lengthPrefix);
        
        await stream.WriteAsync(lengthPrefix, cancellationToken);
        await stream.WriteAsync(body, cancellationToken);
    }

    public static async Task<MessageEnvelope?> ReadMessage(this NetworkStream stream, CancellationToken cancellationToken = default)
    {
        byte[] lengthPrefix = new byte[4];
        int read = await stream.ReadAsync(lengthPrefix, 0, 4, cancellationToken);
        if (read == 0 || cancellationToken.IsCancellationRequested) return null;
        
        if(BitConverter.IsLittleEndian)
            Array.Reverse(lengthPrefix);
        
        int length = BitConverter.ToInt32(lengthPrefix, 0);

        if (length < 0)
            throw new Exception("Invalid message Length");
        
        if(length > MaxMessageSize )
            throw new Exception("Message too large");
        
        byte[] body = new byte[length];
        int offset = 0;
        while (offset < length)
        {
            int bytes = await stream.ReadAsync(body, offset, length - offset, cancellationToken);
            if (bytes == 0 || cancellationToken.IsCancellationRequested)
                throw new Exception("Disconnected mid message");
            
            offset+=bytes;
        }
        string json = Encoding.UTF8.GetString(body);
        return JsonSerializer.Deserialize<MessageEnvelope>(json);
    }
}