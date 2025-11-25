using System.Net;
using System.Net.Sockets;
using System.Text;
using Shared;

namespace Client;

public class Client
{
    private TcpClient _client;
    
    public async Task Connect()
    {
        _client = new TcpClient();
        await _client.ConnectAsync("109.237.37.154", 4545);
    }

    public async Task SendMessage(string message)
    {
        await Messaging.SendMessage(_client.GetStream(), message);
    }

    public async Task<string> ReceiveMessage()
    {
        return await Messaging.ReceiveMessage(_client.GetStream());
    }

    public void Disconnect() => _client.Close();

    public bool IsConnected() => _client.Connected;
}