using System.Net.Sockets;
using Shared;
using Shared.Games;
using Shared.Messages;

namespace Server;

public class Server
{
    private static readonly Dictionary<GameType, TcpClient> GamesQueue = new();
    
    private bool _isRunning;
    
    public async Task StartServer()
    {
        var serverEndPoint = Constants.ServerEndPoint;
        var listener = new TcpListener(serverEndPoint);
        listener.Start();
        _isRunning = true;

        try
        {
            while (_isRunning)
            {
                var client = await listener.AcceptTcpClientAsync();

                _ = Task.Run(() => HandleClientAsync(client));
            }
        }
        finally
        {
            listener.Stop();
            _isRunning = false;
        }
    }

    private static async Task HandleClientAsync(TcpClient client)
    {
        var gameType = await Messaging.ReceiveMessage(client.GetStream());

        switch (gameType)
        {
            case nameof(GameType.TIC_TAC_TOE):
            {
                if (GamesQueue.TryAdd(GameType.TIC_TAC_TOE, client))
                {
                    await Messaging.SendMessage(client.GetStream(), nameof(GameInfo.ENTER_QUEUE));
                    return;
                }
                var playerOne = GamesQueue[GameType.TIC_TAC_TOE];
                var playerTwo = client;

                GamesQueue.Remove(GameType.TIC_TAC_TOE);

                var game = new TicTacToe([playerOne, playerTwo]);

                var gameHandler = new GameHandler(game);
                gameHandler.Initialize();

                _ = Task.Run(() => gameHandler.Start());
                break;
            }
            
            default:
                await Messaging.SendMessage(client.GetStream(), nameof(GameInfo.GAME_NOT_FOUND));
                break;
        }
    }

    // private async Task HandleTicTacToe(TicTacToe ttt)
    // {
    //     var currentPlayer = ttt.GetCurrentPlayer();
    //     var waitingPlayer = ttt.GetWaitingPlayer();
    //     while (!ttt.IsFinished().status)
    //     {
    //         currentPlayer = ttt.GetCurrentPlayer();
    //         waitingPlayer = ttt.GetWaitingPlayer();
    //
    //         var board = ttt.GetBoard();
    //
    //         await Messaging.SendMessage(currentPlayer.GetStream(), $"board {board}");
    //         await Messaging.SendMessage(waitingPlayer.GetStream(), $"board {board}");
    //         
    //         await Messaging.SendMessage(currentPlayer.GetStream(), "play");
    //         await Messaging.SendMessage(waitingPlayer.GetStream(), "wait");
    //
    //         var message = await Messaging.ReceiveMessage(currentPlayer.GetStream());
    //
    //         int.TryParse(message, out var result);
    //
    //         var row = (result - 1) / 3;
    //         var col = (result - 1) % 3;
    //
    //         ttt.MakePlay(row, col);
    //     }
    //
    //     var endBoard = ttt.GetBoard();
    //     var winner = ttt.IsFinished().winner;
    //     
    //     await Messaging.SendMessage(currentPlayer.GetStream(), $"board {endBoard}");
    //     await Messaging.SendMessage(waitingPlayer.GetStream(), $"board {endBoard}");
    //
    //     await Messaging.SendMessage(currentPlayer.GetStream(), $"end {winner}");
    //     await Messaging.SendMessage(waitingPlayer.GetStream(), $"end {winner}");
    // }
}