using DotNetEnv;

namespace Server;

internal static class Program
{
    static async Task Main()
    {
        Env.Load();
        var server = new Server();
        await server.StartServer();
    }
}