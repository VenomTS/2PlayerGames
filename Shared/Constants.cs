using System.Net;

namespace Shared;

public class Constants
{
    private const string _publicIP = "109.237.37.154";

    private static readonly IPAddress ServerIP = IPAddress.Parse(_publicIP);
    private const int ServerPort = 4545;

    public static readonly IPEndPoint ServerEndPoint = new(IPAddress.Any, ServerPort);
    public static readonly IPEndPoint EndPoint = new(ServerIP, ServerPort);
}