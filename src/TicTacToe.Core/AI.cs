namespace TicTacToe;

class AI
{
    private readonly GameRules rules = new();
    public (int x, int y) AIMove(char[,] board, char character, int difficulty, char player1symbol, char player2symbol)
    {
        (int x, int y)? winMove;
        var opponent = character == player1symbol ? player2symbol : player1symbol;
        
        
        switch (difficulty)
        {
            case 1:
                return RandomMove(board);
            case 2:
                winMove = AIWinMoves(board, character);
                if(winMove != null)
                {
                    return winMove.Value;
                }
                return RandomMove(board);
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
                    var defenseMove = PreventOpponentFork(board, character, opponent);
                    if (defenseMove != null)
                    {
                        return defenseMove.Value;
                    }
                }
                return RandomMove(board);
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
                    if(rules.CheckWin(board, character))
                    {
                        count++;
                    }
                    board[i, j] = ' ';
                }
            }
        }
        return count;
    }

    private (int x, int y)? PreventOpponentFork(char[,] board, char character, char opponent)
    {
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

    private (int x, int y) RandomMove(char[,] board)
    {
        List<(int x, int y)> moves = new();
        for (int i = 0; i < board.GetLength(0); i++)
        {
            for (int j = 0; j < board.GetLength(1); j++)
            {
                if(board[i, j] == ' ')
                {
                    moves.Add((i, j));
                }
            }   
        }
        return moves[Random.Shared.Next(moves.Count)];
    }
}
