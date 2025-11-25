using System.Net.Sockets;

namespace Shared.Games;

public interface Games
{
    bool IsSetupRequired();
    (TcpClient movePlayer, TcpClient waitingPlayer) GetPlayers(int moveCount);
    bool IsFinished();
    TcpClient? GetWinner();
    IEnumerable<int> GetLegalMoves();
    bool MakeMove(int move, int moveCount);
    string GetGameState();
}