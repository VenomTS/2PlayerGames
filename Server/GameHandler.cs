using Shared;
using Shared.Games;
using Shared.Messages;

namespace Server;

public class GameHandler(IGames game)
{
    private int _moveCount;

    public void Initialize() => _moveCount = 0;

    public async Task Start()
    {
        if(game.IsSetupRequired())
            await GameSetup();
        await HandleGameLogic();
    }

    private async Task GameSetup()
    {
        
    }

    private async Task HandleGameLogic()
    {
        var (movePlayer, nonMovePlayer) = game.GetPlayers(_moveCount);
        string gameState;
        string message;
        while (!game.IsFinished())
        {
            gameState = game.GetGameState();
            message = nameof(GameInfo.BOARD_STATE) + ";" + gameState;
            await Messaging.SendMessage(movePlayer, nonMovePlayer, message);

            var legalMoves = game.GetLegalMoves();
            var legalMovesReadable = string.Join(",", legalMoves);
            await Messaging.SendMessage(movePlayer, nameof(GameInfo.YOUR_TURN) + ";" + legalMovesReadable);
            await Messaging.SendMessage(nonMovePlayer, nameof(GameInfo.OPPONENT_TURN));

            var response = "";
            while (!response.Contains(nameof(GameInfo.MAKE_MOVE)))
                response = await Messaging.ReceiveMessage(movePlayer);
            
            var success = int.TryParse(response.Split(";")[1], out var move);
            if (!success)
                continue;

            if (!game.MakeMove(move, _moveCount))
                continue;
            
            (movePlayer, nonMovePlayer) = (nonMovePlayer, movePlayer);
            _moveCount = (_moveCount + 1) % 2;
        }
        
        gameState = game.GetGameState();
        message = nameof(GameInfo.BOARD_STATE) + ";" + gameState;
        await Messaging.SendMessage(movePlayer, nonMovePlayer, message);

        var winner = game.GetWinner();
        if (winner == null)
            await Messaging.SendMessage(movePlayer, nonMovePlayer, nameof(GameInfo.DRAW));
        else if (winner == movePlayer)
        {
            await Messaging.SendMessage(movePlayer, nameof(GameInfo.YOU_WON));
            await Messaging.SendMessage(nonMovePlayer, nameof(GameInfo.YOU_LOST));
        }
        else
        {
            await Messaging.SendMessage(nonMovePlayer, nameof(GameInfo.YOU_WON));
            await Messaging.SendMessage(movePlayer, nameof(GameInfo.YOU_LOST));
        }
    }
}