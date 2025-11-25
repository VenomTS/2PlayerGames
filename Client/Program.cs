using System.Net.Sockets;
using Shared;
using Shared.Games;

namespace Client;

class Program
{
    static async Task Main(string[] args)
    {

        var ttt = new TicTacToe([new TcpClient(), new TcpClient()]);

        var boardState = ttt.GetGameState();
        
        Console.WriteLine(boardState);

        // var client = new Client();
        // await client.Connect();
        //
        // await client.SendMessage("tictactoe");
        //
        // while (client.IsConnected())
        // {
        //     var message = await client.ReceiveMessage();
        //     if (message == "waiting")
        //         Console.WriteLine("Waiting for an opponent");
        //     else if (message.Contains("board"))
        //         Console.WriteLine(message.Remove(0, 6));
        //     else if (message == "play")
        //     {
        //         Console.WriteLine("Enter a number between 1 and 9 (inclusive): ");
        //         var input = Console.ReadLine();
        //         await client.SendMessage(input!);
        //     }
        //     else if(message == "wait")
        //         Console.WriteLine("Waiting for an opponent's move");
        //     else if (message.Contains("end"))
        //     {
        //         Console.WriteLine($"Game ended - Winner is: {message.Remove(0, 4).ToUpper()}");
        //         client.Disconnect();
        //     }
        // }
    }
}