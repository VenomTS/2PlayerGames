using System.Net.Sockets;
using System.Net.WebSockets;

namespace Shared.Games;

public class TicTacToe : IGames
{
    private readonly WebSocket _playerX;
    private readonly WebSocket _playerY;

    private static readonly Random random = new();

    private const int Rows = 3;
    private const int Cols = 3;

    private readonly PlayerMarkers[,] _board = new PlayerMarkers[Rows, Cols]; 

    public TicTacToe(WebSocket[] players)
    {
        _playerX = players[0];
        _playerY = players[1];

        if (random.Next(2) == 0)
            (_playerX, _playerY) = (_playerY, _playerX);

        GenerateBoard();
    }

    private void GenerateBoard()
    {
        for (var i = 0; i < Rows; i++)
        for (var j = 0; j < Cols; j++)
            _board[i, j] = PlayerMarkers.Unoccupied;
    }

    public bool IsSetupRequired() => false;

    public (WebSocket movePlayer, WebSocket waitingPlayer) GetPlayers(int moveCount)
    {
        return moveCount % 2 == 0 ? (_playerX, _playerY) : (_playerY, _playerX);
    }

    public bool IsFinished()
    {
        for (var i = 0; i < Rows; i++)
        {
            if (_board[i, 0] == _board[i, 1] && 
                _board[i, 1] == _board[i, 2] &&
                _board[i, 0] != PlayerMarkers.Unoccupied)
                return true;
            
            if (_board[0, i] == _board[1, i] && 
                _board[1, i] == _board[2, i] &&
                _board[0, i] != PlayerMarkers.Unoccupied)
                return true;
        }

        if (_board[0, 0] == _board[1, 1] &&
            _board[1, 1] == _board[2, 2] &&
            _board[0, 0] != PlayerMarkers.Unoccupied)
            return true;

        if (_board[2, 0] == _board[1, 1] &&
            _board[1, 1] == _board[0, 2] &&
            _board[2, 0] != PlayerMarkers.Unoccupied)
            return true;
        
        for(var i = 0; i < Rows; i++)
            for(var j = 0; j < Cols; j++)
                if (_board[i, j] == PlayerMarkers.Unoccupied)
                    return false;

        return true;
    }

    public WebSocket? GetWinner()
    {
        for (var i = 0; i < Rows; i++)
        {
            if (_board[i, 0] == _board[i, 1] && 
                _board[i, 1] == _board[i, 2] &&
                _board[i, 0] != PlayerMarkers.Unoccupied)
                return _board[i, 0] == PlayerMarkers.PlayerOne ? _playerX : _playerY;
            
            if (_board[0, i] == _board[1, i] && 
                _board[1, i] == _board[2, i] &&
                _board[0, i] != PlayerMarkers.Unoccupied)
                return _board[0, i] == PlayerMarkers.PlayerOne ? _playerX : _playerY;
        }

        if (_board[0, 0] == _board[1, 1] &&
            _board[1, 1] == _board[2, 2] &&
            _board[0, 0] != PlayerMarkers.Unoccupied)
            return _board[0, 0] == PlayerMarkers.PlayerOne ? _playerX : _playerY;

        if (_board[2, 0] == _board[1, 1] &&
            _board[1, 1] == _board[0, 2] &&
            _board[2, 0] != PlayerMarkers.Unoccupied)
            return _board[2, 0] == PlayerMarkers.PlayerOne ? _playerX : _playerY;

        return null;
    }

    public IEnumerable<int> GetLegalMoves()
    {
        var legalMoves = new List<int>();
        for(var i = 0; i < Rows; i++)
            for(var j = 0; j < Cols; j++)
                if(_board[i, j] == PlayerMarkers.Unoccupied)
                    legalMoves.Add(i * Rows + j);

        return legalMoves;
    }

    public bool MakeMove(int move, int moveCount)
    {
        var legalMoves = GetLegalMoves();
        if (!legalMoves.Contains(move))
            return false;

        var row = move / 3;
        var col = move % 3;

        _board[row, col] = moveCount % 2 == 0 ? PlayerMarkers.PlayerOne : PlayerMarkers.PlayerTwo;
        return true;
    }

    public string GetGameState()
    {
        var boardState = string.Join(',', _board.Cast<PlayerMarkers>());
        return boardState;
    }
}