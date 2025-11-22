// See https://aka.ms/new-console-template for more information

using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;


var server = new TcpServer.TcpServer();

await server.Run();

server.Dispose();
