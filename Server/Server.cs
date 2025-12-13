using System.Net;
using System.Net.WebSockets;
using Shared;
using Shared.Games;
using Shared.Messages;

namespace Server;

public class Server
{
    private static readonly Dictionary<GameType, WebSocket> GamesQueue = new();
    
    private bool _isRunning;

    public async Task StartServer()
    {
        var environmentPort = Environment.GetEnvironmentVariable("PORT");
        if(environmentPort == null)
            throw new Exception("Environment variable PORT not found");
        var port = int.Parse(environmentPort);
        
        var listener = new HttpListener();
        listener.Prefixes.Add($"http://+:{port}/ws/");
        listener.Start();
        _isRunning = true;

        try
        {
            while (_isRunning)
            {
                var context = await listener.GetContextAsync();
                
                if (context.Request.IsWebSocketRequest)
                {
                    _ = Task.Run(async () =>
                    {
                        var wsContext = await context.AcceptWebSocketAsync(null);
                        await HandleClientAsync(wsContext.WebSocket);
                    });
                }
                else
                {
                    context.Response.StatusCode = 400;
                    context.Response.Close();
                }
            }
        }
        finally
        {
            listener.Stop();
            _isRunning = false;
        }
    }
    
    private async Task HandleClientAsync(WebSocket client)
    {
        var gameType = await Messaging.ReceiveMessage(client);
        
        switch (gameType)
        {
            case nameof(GameType.TIC_TAC_TOE):
            {
                await Messaging.SendMessage(client, nameof(GameInfo.ENTER_QUEUE));
                if (GamesQueue.TryAdd(GameType.TIC_TAC_TOE, client))
                    return;
                
                var playerOne = GamesQueue[GameType.TIC_TAC_TOE];
                var playerTwo = client;

                GamesQueue.Remove(GameType.TIC_TAC_TOE);
                
                await Messaging.SendMessage(playerOne, playerTwo, nameof(GameInfo.START_GAME));

                var game = new TicTacToe([playerOne, playerTwo]);

                var gameHandler = new GameHandler(game);
                gameHandler.Initialize();

                _ = Task.Run(() => gameHandler.Start());
                
                Console.WriteLine("Playing TTT");
                
                break;
            }

            case nameof(GameType.CONNECT_FOUR):
            {
                await Messaging.SendMessage(client, nameof(GameInfo.ENTER_QUEUE));
                if (GamesQueue.TryAdd(GameType.CONNECT_FOUR, client))
                    return;
                
                var playerOne = GamesQueue[GameType.CONNECT_FOUR];
                var playerTwo = client;

                GamesQueue.Remove(GameType.CONNECT_FOUR);
                
                await Messaging.SendMessage(playerOne, playerTwo, nameof(GameInfo.START_GAME));

                var game = new ConnectFour([playerOne, playerTwo]);

                var gameHandler = new GameHandler(game);
                gameHandler.Initialize();

                _ = Task.Run(() => gameHandler.Start());
                break;
            }
            
            default:
                await Messaging.SendMessage(client, nameof(GameInfo.GAME_NOT_FOUND));
                break;
        }
    }
}