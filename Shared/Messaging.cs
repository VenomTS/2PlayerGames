using System.Net.Sockets;
using System.Text;

namespace Shared;

public class Messaging
{
    private const int BufferSize = 1024;
    
    public static async Task SendMessage(NetworkStream stream, string message)
    {
        message = message.ToLower();
        byte[] data = Encoding.UTF8.GetBytes(message);
        int messageLength = data.Length;

        byte[] lengthBytes = BitConverter.GetBytes(messageLength);
        await stream.WriteAsync(lengthBytes, 0, lengthBytes.Length);

        int bytesSent = 0;
        while (bytesSent < messageLength)
        {
            int chunkSize = Math.Min(BufferSize, messageLength - bytesSent);
            await stream.WriteAsync(data, bytesSent, chunkSize);
            bytesSent += chunkSize;
        }
    }

    public static async Task<string> ReceiveMessage(NetworkStream stream)
    {
        byte[] lengthBytes = new byte[4];
        int bytesRead = 0;

        while (bytesRead < 4)
        {
            int read = await stream.ReadAsync(lengthBytes, bytesRead, 4 - bytesRead);
            if (read == 0)
                throw new IOException("Connection closed while reading message length");
            bytesRead += read;
        }

        int messageLength = BitConverter.ToInt32(lengthBytes, 0);
        byte[] data = new byte[messageLength];
        int totalRead = 0;

        while (totalRead < messageLength)
        {
            int chunkSize = Math.Min(BufferSize, messageLength - totalRead);
            int read = await stream.ReadAsync(data, totalRead, chunkSize);
            if (read == 0)
                throw new IOException("Connection closed while reading the message");
            totalRead += read;
        }

        return Encoding.UTF8.GetString(data);
    }

    public static async Task SendMessage(NetworkStream firstStream, NetworkStream secondStream, string message)
    {
        await SendMessage(firstStream, message);
        await SendMessage(secondStream, message);
    }
}