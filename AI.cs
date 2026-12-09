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
                x = random.Next(board.GetLength(0));
                y = random.Next(board.GetLength(1));
                return (x, y);
            case 2:
                winMove = AIWinMoves(board, character);
                if(winMove != null)
                {
                    return winMove.Value;
                }
                x = random.Next(board.GetLength(0));
                y = random.Next(board.GetLength(1));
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
                var opponentFork = FindFork(board, opponent);
                if(opponentFork != null)
                {
                    var defenseMove = PreventOpponentFork(board, character);
                    if (defenseMove != null)
                    {
                        return defenseMove.Value;
                    }
                }
                x = random.Next(board.GetLength(0));
                y = random.Next(board.GetLength(1));
                return (x, y);
            default:
                throw new ArgumentOutOfRangeException(nameof(difficulty), "Ungültiger Schwierigkeitsgrad.");
        }
    }

    private (int x, int y)? AIWinMoves(char[,] board, char character)
    {
        for(int i = 0; i < board.GetLength(0); i++)
        {
            int countCharacterHorizontal = 0;
            int countEmptyHorizontal = 0;
            int emptyColumn = -1;
            int countCharacterVertical = 0;
            int countEmptyVertical = 0;
            int emptyRow = -1;
            
            for (int j = 0; j < board.GetLength(1); j++)
            {
                // Horizontale Prüfungen
                if (board[i, j] == character)
                {
                    countCharacterHorizontal++;
                }
                else if (board[i, j] == ' ')
                {
                    countEmptyHorizontal++;
                    emptyColumn = j;
                }
                // Vertikale Prüfungen
                if(board[j, i] == character)
                {
                    countCharacterVertical++;
                }
                else if(board[j, i] == ' ')
                {
                    countEmptyVertical++;
                    emptyRow = j;   
                }
            }
            if(board.GetLength(1) - 1 == countCharacterHorizontal && countEmptyHorizontal == 1)
            {
                return(i, emptyColumn);
            }
            if(board.GetLength(0) - 1 == countCharacterVertical && countEmptyVertical == 1)
            {
                return(emptyRow, i);
            }
        }

        int countCharacterDiagonalLeftToRight = 0;
        int countCharacterDiagonalRightToLeft = 0;
        int countEmptyFieldLeftToRight = 0;
        int countEmptyFieldRightToLeft = 0;
        int emptyFieldLeftToRight = -1;
        int emptyRowRightToLeft = -1;
        int emptyColumnRightToLeft = -1;
        // Diagonale Prüfungen
        for (int i = 0; i < board.GetLength(1); i++)
        {
            if(board[i, i] == character)
            {
                countCharacterDiagonalLeftToRight++;
            }
            else if(board[i, i] == ' ')
            {
                countEmptyFieldLeftToRight++;
                emptyFieldLeftToRight = i;
            }
            if(board[i, board.GetLength(1) - 1 - i] == character)
            {
                countCharacterDiagonalRightToLeft++;
            }
            else if(board[i, board.GetLength(1) - 1 - i] == ' ')
            {
                countEmptyFieldRightToLeft++;
                emptyRowRightToLeft = i;
                emptyColumnRightToLeft = board.GetLength(1) - 1 - i;
            }
        }
        if(board.GetLength(1) - 1 == countCharacterDiagonalLeftToRight && countEmptyFieldLeftToRight == 1)
        {
            return(emptyFieldLeftToRight, emptyFieldLeftToRight);
        }
        if(board.GetLength(1) - 1 == countCharacterDiagonalRightToLeft && countEmptyFieldRightToLeft == 1)
        {
            return(emptyRowRightToLeft, emptyColumnRightToLeft);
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
        int countDiagonalLefttoRight = 0;
        int countDiagonalRighttoLeft = 0;

        for (int i = 0; i < board.GetLength(0); i++)
        {
            int countHorizontal = 0;
            int countVertical = 0;
            for(int j = 0; j < board.GetLength(1); j++)
            {
                if (board[i, j] == character)
                { 
                    countHorizontal++;
                }
                if (board[j, i] == character)
                { 
                    countVertical++;
                }
            }
            if(board.GetLength(1) == countHorizontal)
            {
                return true;
            }
            if(board.GetLength(1) == countVertical)
            {
                return true;
            }
            if(board[i, i] == character)
            {
                countDiagonalLefttoRight++;
            }
            if(board[board.GetLength(0) - 1 - i, i] == character)
            {            
                countDiagonalRighttoLeft++;
            }
        }
        if(board.GetLength(1) == countDiagonalLefttoRight)
        {
            return true;
        }  
        if(board.GetLength(1) == countDiagonalRighttoLeft)
        {
            return true;
        }
        return false;
    }

    private (int x, int y)? PreventOpponentFork(char[,] board, char character)
    {
        char opponent = character == 'X' ? 'O' : 'X';

        for (int i = 0; i < board.GetLength(0); i++)
        {
            for (int j = 0; j < board.GetLength(1); j++)
            {
                if (board[i, j] == ' ')
                {
                    board[i, j] = character;

                    var opponentFork = FindFork(board, opponent);

                    board[i, j] = ' ';

                    if (opponentFork == null)
                    {
                        return (i, j);
                    }
                }
            }
        }
        return null;
    }
  public void TestFork4x4()
{
    char[,] board = new char[4, 4];

    for (int i = 0; i < board.GetLength(0); i++)
    {
        for (int j = 0; j < board.GetLength(1); j++)
        {
            board[i, j] = ' ';
        }
    }

    board[0, 0] = 'X';
    board[0, 1] = 'X';
    board[1, 2] = 'X';
    board[2, 2] = 'X';

    board[1, 1] = 'O';
    board[2, 0] = 'O';

    var fork = FindFork(board, 'X');

    Console.WriteLine($"Gefundene Gabel: {fork}");
}  
}
