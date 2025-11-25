using Shared;
using Shared.Games;
using Shared.Messages;

namespace Server;

public class GameHandler(Games game)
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
            await Messaging.SendMessage(movePlayer.GetStream(), nonMovePlayer.GetStream(), message);

            var legalMoves = game.GetLegalMoves();
            await Messaging.SendMessage(movePlayer.GetStream(), nameof(GameInfo.YOUR_TURN) + ";" + legalMoves);
            await Messaging.SendMessage(nonMovePlayer.GetStream(), nameof(GameInfo.OPPONENT_TURN));

            var response = "";
            while (!response.Contains(nameof(GameInfo.MAKE_MOVE)))
                response = await Messaging.ReceiveMessage(movePlayer.GetStream());
            
            var success = int.TryParse(message.Split(";")[1], out var move);
            if (!success)
                continue;

            if (!game.MakeMove(move, _moveCount))
                continue;
            
            (movePlayer, nonMovePlayer) = (nonMovePlayer, movePlayer);
            _moveCount = (_moveCount + 1) % 2;
        }
        
        gameState = game.GetGameState();
        message = nameof(GameInfo.BOARD_STATE) + ";" + gameState;
        await Messaging.SendMessage(movePlayer.GetStream(), nonMovePlayer.GetStream(), message);

        var winner = game.GetWinner();
        if (winner == null)
            await Messaging.SendMessage(movePlayer.GetStream(), nonMovePlayer.GetStream(),
                nameof(GameInfo.GAME_ENDED) + ";" + nameof(GameInfo.DRAW));

        if (winner == movePlayer)
        {
            await Messaging.SendMessage(movePlayer.GetStream(), nameof(GameInfo.YOU_WON));
            await Messaging.SendMessage(nonMovePlayer.GetStream(), nameof(GameInfo.YOU_LOST));
        }
        else
        {
            await Messaging.SendMessage(nonMovePlayer.GetStream(), nameof(GameInfo.YOU_WON));
            await Messaging.SendMessage(movePlayer.GetStream(), nameof(GameInfo.YOU_LOST));
        }
    }
}