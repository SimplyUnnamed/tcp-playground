// See https://aka.ms/new-console-template for more information


using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Messages;
using Spectre.Console;
using TcpChatClient;


var messages = new ConcurrentBag<ChatMessageRecieved>();
CancellationTokenSource source = new CancellationTokenSource();

var name = AnsiConsole.Prompt(new TextPrompt<string>("What is your name?"));

AnsiConsole.Clear();
AnsiConsole.WriteLine("... connection");

var client = new TcpClient("127.0.0.1", 6000);
var tcpConnection = new TcpClientConnection()
{
    Client = client,
    Connection = new()
    {
        Id = Guid.NewGuid().ToString(),
        Name = name
    },
    CancellationToken = source.Token,
    OnMessageReceived = (msg) =>
    {
        messages.Add(new ChatMessageRecieved()
        {
            Message = msg,
            RecievedAt = DateTime.Now
        });
        return Task.CompletedTask;
    }
};

var stream = tcpConnection.Client.GetStream();
await stream.SendMessage(MessageTypes.ConnectMessage, tcpConnection.Connection);
StringBuilder message = new();
var readConsoleFunction = async () =>
{
    while (source.Token.IsCancellationRequested == false)
    {
        var key = Console.ReadKey();
        

        if (char.IsLetterOrDigit(key.KeyChar) || char.IsPunctuation(key.KeyChar))
        {
            message.Append(key.KeyChar);
            continue;
        }
        
        switch (key.Key)
        {
            case ConsoleKey.Spacebar:
                message.Append(key.KeyChar);
                break;
            case ConsoleKey.Escape:
                source.Cancel();
                break;
            case ConsoleKey.Enter:
                await tcpConnection.SendMessage(message.ToString());
                message.Clear();
                break;
            case ConsoleKey.Backspace:
                message.Remove(message.Length - 1, 1);
                break;
        }
    }
};

var thread = new Thread(() =>
{
    Thread.CurrentThread.IsBackground = true;
    var readConsoleTask = readConsoleFunction();
});
thread.Start();
_ = tcpConnection.Listen();

while (source.IsCancellationRequested == false)
{
    await Task.Delay(300);
    RenderConsole();
}

tcpConnection.Dispose();

void RenderConsole()
{
    AnsiConsole.Clear();
    var newMessage = $"Message: {message}";
    Console.WriteLine(newMessage);
    Console.WriteLine("-------- Recieved Messages -------");
    foreach (var msg in messages.OrderBy(msg => msg.RecievedAt))
    {
        Console.WriteLine($"[{msg.RecievedAt:HH:mm:ss.fff}] {msg.Message.Name}]: {msg.Message.Content}");
    }
    Console.SetCursorPosition(newMessage.Length, 0);
}

