using System.Net.WebSockets;

namespace Shared.Games;

public class ConnectFour : IGames
{
    
    // NOTE: BOTTOM LEFT IS (0, 0), TOP RIGHT IS (5, 6)
    
    private readonly WebSocket _playerRed;
    private readonly WebSocket _playerYellow;

    private static readonly Random random = new();

    private const int Rows = 6;
    private const int Cols = 7;
    
    private readonly PlayerMarkers[,] _board = new PlayerMarkers[Rows, Cols];

    private readonly int[] _lowestRow = new int[Cols];
    
    public ConnectFour(WebSocket[] players)
    {
        _playerRed = players[0];
        _playerYellow = players[1];

        if (random.Next(2) == 0)
            (_playerRed, _playerYellow) = (_playerYellow, _playerRed);

        GenerateBoard();
    }
    
    private void GenerateBoard()
    {
        for (var i = 0; i < Rows; i++)
        for (var j = 0; j < Cols; j++)
            _board[i, j] = PlayerMarkers.Unoccupied;
    }
    
    public bool IsSetupRequired()
    {
        return false;
    }

    public (WebSocket movePlayer, WebSocket waitingPlayer) GetPlayers(int moveCount)
    {
        return moveCount % 2 == 0 ? (_playerRed, _playerYellow) : (_playerYellow, _playerRed);
    }

    public bool IsFinished()
    {
        for (var row = 0; row < Rows - 3; row++)
        {
            for (var col = 0; col < Cols; col++)
            {
                if (_board[row, col] == _board[row + 1, col] && _board[row + 1, col] == _board[row + 2, col] &&
                    _board[row + 2, col] == _board[row + 3, col] && _board[row, col] != PlayerMarkers.Unoccupied)
                    return true;
            }
        }

        for (var col = 0; col < Cols - 3; col++)
        {
            for (var row = 0; row < Rows; row++)
            {
                if (_board[row, col] == _board[row, col + 1] && _board[row, col + 1] == _board[row, col + 2] &&
                    _board[row, col + 2] == _board[row, col + 3] && _board[row, col] != PlayerMarkers.Unoccupied)
                    return true;
            }
        }

        for (var row = 0; row < Rows - 3; row++)
        {
            for (var col = 0; col < Cols - 3; col++)
            {
                if (_board[row, col] == _board[row + 1, col + 1] &&
                    _board[row + 1, col + 1] == _board[row + 2, col + 2] &&
                    _board[row + 2, col + 2] == _board[row + 3, col + 3] &&
                    _board[row, col] != PlayerMarkers.Unoccupied)
                    return true;
            }
        }

        for (var row = Rows - 1; row > 2; row--)
        {
            for (var col = 0; col < Cols - 3; col++)
            {
                if (_board[row, col] == _board[row - 1, col + 1] &&
                    _board[row - 1, col + 1] == _board[row - 2, col + 2] &&
                    _board[row - 2, col + 2] == _board[row - 3, col + 3] &&
                    _board[row, col] != PlayerMarkers.Unoccupied)
                    return true;
            }
        }

        return _board.Cast<PlayerMarkers>().All(spot => spot != PlayerMarkers.Unoccupied);
    }

    public WebSocket? GetWinner()
    {
        for (var row = 0; row < Rows - 3; row++)
        {
            for (var col = 0; col < Cols; col++)
            {
                if (_board[row, col] == _board[row + 1, col] && _board[row + 1, col] == _board[row + 2, col] &&
                    _board[row + 2, col] == _board[row + 3, col] && _board[row, col] != PlayerMarkers.Unoccupied)
                    return _board[row, col] == PlayerMarkers.PlayerOne ? _playerRed : _playerYellow;
            }
        }

        for (var col = 0; col < Cols - 3; col++)
        {
            for (var row = 0; row < Rows; row++)
            {
                if (_board[row, col] == _board[row, col + 1] && _board[row, col + 1] == _board[row, col + 2] &&
                    _board[row, col + 2] == _board[row, col + 3] && _board[row, col] != PlayerMarkers.Unoccupied)
                    return _board[row, col] == PlayerMarkers.PlayerOne ? _playerRed : _playerYellow;
            }
        }

        for (var row = 0; row < Rows - 3; row++)
        {
            for (var col = 0; col < Cols - 3; col++)
            {
                if (_board[row, col] == _board[row + 1, col + 1] &&
                    _board[row + 1, col + 1] == _board[row + 2, col + 2] &&
                    _board[row + 2, col + 2] == _board[row + 3, col + 3] &&
                    _board[row, col] != PlayerMarkers.Unoccupied)
                    return _board[row, col] == PlayerMarkers.PlayerOne ? _playerRed : _playerYellow;
            }
        }

        for (var row = Rows - 1; row > 2; row--)
        {
            for (var col = 0; col < Cols - 3; col++)
            {
                if (_board[row, col] == _board[row - 1, col + 1] &&
                    _board[row - 1, col + 1] == _board[row - 2, col + 2] &&
                    _board[row - 2, col + 2] == _board[row - 3, col + 3] &&
                    _board[row, col] != PlayerMarkers.Unoccupied)
                    return _board[row, col] == PlayerMarkers.PlayerOne ? _playerRed : _playerYellow;
            }
        }

        return null;
    }

    public IEnumerable<int> GetLegalMoves()
    {
        var legalMoves = new List<int>();
        for (var col = 0; col < Cols; col++)
        {
            if (_lowestRow[col] >= 6)
                continue;

            legalMoves.Add(col);
        }
        return legalMoves;
    }

    public bool MakeMove(int move, int moveCount)
    {
        var legalMoves = GetLegalMoves();
        if (!legalMoves.Contains(move))
            return false;
        
        var row = _lowestRow[move]++;
        _board[row, move] = moveCount % 2 == 0 ? PlayerMarkers.PlayerOne : PlayerMarkers.PlayerTwo;
        return true;
    }

    public string GetGameState()
    {
        var boardState = string.Join(',', _board.Cast<PlayerMarkers>());
        return boardState;
    }
}