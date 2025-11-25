using System.Net.Sockets;

namespace Server;

class Program
{
    static async Task Main(string[] args)
    {
        var server = new Server();
        await server.StartServer();
    }
}