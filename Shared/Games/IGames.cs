using System.Net.WebSockets;

namespace Shared.Games;

public interface IGames
{
    bool IsSetupRequired();
    (WebSocket movePlayer, WebSocket waitingPlayer) GetPlayers(int moveCount);
    bool IsFinished();
    WebSocket? GetWinner();
    IEnumerable<int> GetLegalMoves();
    bool MakeMove(int move, int moveCount);
    string GetGameState();
}