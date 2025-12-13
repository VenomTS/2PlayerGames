using System.Net.WebSockets;
using System.Text;

namespace Shared;

public static class Messaging
{
    private const int BufferSize = 1024;
    
    public static async Task SendMessage(WebSocket socket, string message)
    {
        if (socket.State != WebSocketState.Open)
            return;

        var data = Encoding.UTF8.GetBytes(message);
        var buffer = new ArraySegment<byte>(data);

        await socket.SendAsync(
            buffer,
            WebSocketMessageType.Text,
            endOfMessage: true,
            cancellationToken: CancellationToken.None
        );
    }
    
    public static async Task<string> ReceiveMessage(WebSocket socket)
    {
        var buffer = new byte[BufferSize];
        var resultBuffer = new ArraySegment<byte>(buffer);

        using var ms = new MemoryStream();

        while (true)
        {
            var result = await socket.ReceiveAsync(resultBuffer, CancellationToken.None);

            if (result.MessageType == WebSocketMessageType.Close)
                throw new IOException("WebSocket closed");

            ms.Write(buffer, 0, result.Count);

            if (result.EndOfMessage)
                break;
        }

        return Encoding.UTF8.GetString(ms.ToArray());
    }
    
    public static async Task SendMessage(WebSocket firstSocket, WebSocket secondSocket, string message)
    {
        await SendMessage(firstSocket, message);
        await SendMessage(secondSocket, message);
    }
}