namespace TicTacToe;

class AI
{
    Random random = new();
    public (int x, int y) AIMove(char[,] board, char character, int difficulty)
    {
        int x;
        int y;
        (int x, int y)? winMove;
        var opponent = character == 'X' ? 'O' : 'X';
        
        switch (difficulty)
        {
            case 1:
                x = random.Next(3);
                y = random.Next(3);
                return (x, y);
            case 2:
                winMove = AIWinMoves(board, character);
                if(winMove != null)
                {
                    return winMove.Value;
                }
                x = random.Next(3);
                y = random.Next(3);
                return (x, y);
            case 3:
                winMove = AIWinMoves(board, character);
                if(winMove != null)
                {
                    return winMove.Value;
                }
                var blockMove = AIWinMoves(board, opponent);
                if(blockMove != null)
                {
                    return blockMove.Value;
                }
                var forkMove = FindFork(board, character);
                if(forkMove != null)
                {
                    return forkMove.Value;
                }
                x = random.Next(3);
                y = random.Next(3);
                return (x, y);
            default:
                throw new ArgumentOutOfRangeException(nameof(difficulty), "Ungültiger Schwierigkeitsgrad.");
        }
    }

    private (int x, int y)? AIWinMoves(char[,] board, char character)
    {
        for(int i = 0; i < board.GetLength(0); i++)
        {
            // Horizontale Prüfungen
            if(board[i, 0] == character && board[i, 1] == character && board[i, 2] == ' ')
            {
                return(i, 2);
            }
            else if(board[i, 0] == character && board[i, 1] == ' ' && board[i, 2] == character)
            {
                return(i, 1);
            }
            else if(board[i, 0] == ' ' && board[i, 1] == character && board[i, 2] == character)
            {
                return(i, 0);
            }
            // Vertikale Prüfungen
            if(board[0, i] == character && board[1, i] == character && board[2, i] == ' ')
            {
                return(2, i);
            }
            else if(board[0, i] == character && board[1, i] == ' ' && board[2, i] == character)
            {
                return(1, i);
            }
            else if(board[0, i] == ' ' && board[1, i] == character && board[2, i] == character)
            {
                return(0, i);
            }
        }
        // Diagonale Prüfungen
        if(board[0, 0] == character && board[1, 1] == character && board[2, 2] == ' ')
        {
            return(2, 2);
        }
        else if(board[0, 0] == character && board[1, 1] == ' ' && board[2, 2] == character)
        {
            return(1, 1);
        }
        else if(board[0, 0] == ' ' && board[1, 1] == character && board[2, 2] == character)
        {
            return(0, 0);
        }
        else if(board[2, 0] == character && board[1, 1] == character && board[0, 2] == ' ')
        {
            return(0, 2);
        }
        else if(board[2, 0] == character && board[1, 1] == ' ' && board[0, 2] == character)
        {
            return(1, 1);
        }
        else if(board[2, 0] == ' ' && board[1, 1] == character && board[0, 2] == character)
        {
            return(2, 0);
        }
        return null;
    }

    private (int x, int y)? FindFork(char[,] board, char character)
    {
        for (int i = 0; i < board.GetLength(0); i++)
        {
            for (int j = 0; j < board.GetLength(1); j++)
            {
                if(board[i, j] == ' ')
                {
                    board[i, j] = character;
                    var fork = CountWinningMoves(board, character);
                    board[i, j] = ' ';
                    if(fork >= 2)
                    {
                        return (i, j);
                    }
                }
            }
        }
        return null;
    }

    private int CountWinningMoves(char[,] board, char character)
    {
        int count = 0;

        for (int i = 0; i < board.GetLength(0); i++)
        {
            for (int j = 0; j < board.GetLength(1); j++)
            {
                if(board[i, j] == ' ')
                {
                    board[i, j] = character;
                    if(CheckWin(board, character))
                    {
                        count++;
                    }
                    board[i, j] = ' ';
                }
            }
        }
        return count;
    }

    private bool CheckWin(char[,] board, char character)
    {
        for (int i = 0; i < board.GetLength(0); i++)
        {
            if (board[i, 0] == character && board[i, 1] == character && board[i, 2] == character)
            { 
                return true;
            }
            else if (board[0, i] == character && board[1, i] == character && board[2, i] == character)
            { 
                return true;
            }
        }
        if(board[0, 0] == character && board[1, 1] == character && board[2, 2] == character)
        {
            return true;
        }
        else if(board[2, 0] == character && board[1, 1] == character && board[0, 2] == character)
        {            
            return true;
        }
        return false;
    }
}
