using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using Messages;

namespace TcpServer;

public class TcpServer : IDisposable
{

    public readonly TcpListener Listener;

    public CancellationTokenSource Source = new();

    public readonly ConcurrentDictionary<string, TcpServerConnection> Connections = new();

    public TcpServer()
    {
        Listener = new TcpListener(IPAddress.Loopback, 6000);
        Listener.Start();
        Console.WriteLine("Server started on port 6000");
    }
    

    public Task DisconnectClient(string id)
    {
        if (Connections.TryGetValue(id, out var connection))
        {
            connection.Dispose();
            Connections.Remove(id, out _);
        }
        return Task.CompletedTask;
    }

    public async Task Broadcast(MessageEnvelope envelope)
    {
        var throttle = new SemaphoreSlim(1, 5);
        var enumerable = Connections.Values.Select(async (con) =>
        {
            await throttle.WaitAsync();
            try
            {
                var stream = con.Client.GetStream();
                await stream.SendMessage(envelope.Type, envelope.Data);
            }
            catch
            {
                await DisconnectClient(con.Connection.Id);
            }
            finally
            {
                throttle.Release();
            }
        });

        await Task.WhenAll(enumerable);
    }

    public async Task Run()
    {
        try
        {
            while (true)
            {
                var client = await Listener.AcceptTcpClientAsync(Source.Token);
                Console.WriteLine($"Client connected... awaiting connection details");

                if (Source.Token.IsCancellationRequested)
                {
                    continue;
                }

                var stream = client.GetStream();
                try
                {
                    var message = await stream.ReadMessage();

                    if (message == null)
                    {
                        throw new Exception("Connection closed...");
                    }

                    if (message.Type != "connect")
                        throw new ApplicationException("Client attempted to connect, but didnt provide handshake");


                    var connection = JsonSerializer.Deserialize<Connection>(message.Data.ToString() ?? "");
                    if (connection == null)
                        throw new ApplicationException("Client attempted to connect, but didnt provide handshake");

                    Console.WriteLine($"Client connected with ID {connection.Id}");
                    
                    var tcpconnection =  new TcpServerConnection()
                    {
                        Connection = connection,
                        Client = client,
                        Server = this,
                        CancellationToken = Source.Token
                    };
                    if (!Connections.TryAdd(connection.Id,tcpconnection))
                    {
                        throw new ApplicationException("Client Client already exists with this ID");
                    }

                    _ = tcpconnection.Listen();

                }
                catch
                {
                    client.Dispose();
                }

            }
        }
        finally
        {
            foreach (var vp in Connections)
            {
                vp.Value.Dispose();
                Connections.Remove(vp.Key, out _);
            }
        }

    }

    public void Dispose()
    {
        Listener.Dispose();
        Source.Dispose();
    }
}