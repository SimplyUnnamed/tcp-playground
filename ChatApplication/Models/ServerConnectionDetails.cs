using System.Diagnostics.CodeAnalysis;
using System.Net;

namespace ChatApplication.Models;

public class ServerConnectionDetails
{
    public string? Name { get; private set; }
    
    public IPAddress? ServerAddress { get; private set; }
    
    public int? Port { get; private set; }

    [MemberNotNullWhen(true, nameof(Name))]
    [MemberNotNullWhen(true, nameof(ServerAddress))]
    [MemberNotNullWhen(true, nameof(Port))]
    public bool IsConfigured { get; private set; }


    public void Apply(string name, string ipAddress, int port = 6000)
    {
        Name=name;
        ServerAddress = IPAddress.Parse(ipAddress);
        Port = port;
        IsConfigured = true;
    }
}