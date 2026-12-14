namespace TicTacToe;

/// <summary>
/// Berechnet AI-Zuege mit drei Schwierigkeitsstufen.
/// </summary>
class AI
{
    private readonly GameRules rules = new();
    /// <summary>
    /// Waehlt anhand des Schwierigkeitsgrads einen Zug fuer das angegebene Symbol.
    /// </summary>
    /// <param name="board">Aktuelles Spielfeld.</param>
    /// <param name="character">Symbol der aktiven AI.</param>
    /// <param name="difficulty">Schwierigkeitsgrad von 1 bis 3.</param>
    /// <param name="player1symbol">Symbol von Spieler 1.</param>
    /// <param name="player2symbol">Symbol von Spieler 2.</param>
    /// <returns>Koordinaten des ausgewaehlten Zuges.</returns>
    public (int x, int y) AIMove(char[,] board, char character, int difficulty, char player1symbol, char player2symbol)
    {
        (int x, int y)? winMove;
        var opponent = character == player1symbol ? player2symbol : player1symbol;
        
        // Die Stufen bauen aufeinander auf: Zufall, eigener Gewinnzug, taktische Abwehr.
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
                // Vor einer Fork-Strategie wird ein unmittelbarer gegnerischer Sieg blockiert.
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
                // Eine gegnerische Doppelchance muss moeglichst schon im Ansatz verhindert werden.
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

    // Sucht ein freies Feld, das eine vollstaendige Gewinnreihe ergänzt.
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
                // Horizontale Pruefungen
                if (board[i, j] == character)
                {
                    countCharacterHorizontal++;
                }
                else if (board[i, j] == ' ')
                {
                    countEmptyHorizontal++;
                    emptyColumn = j;
                }
                // Vertikale Pruefungen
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
        // Diagonale Pruefungen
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

    // Ein Fork erzeugt mindestens zwei moegliche Gewinnzuege für den naechsten Zug.
    private (int x, int y)? FindFork(char[,] board, char character)
    {
        for (int i = 0; i < board.GetLength(0); i++)
        {
            for (int j = 0; j < board.GetLength(1); j++)
            {
                if(board[i, j] == ' ')
                {
                    // Probespielzug: Das Feld wird nach der Bewertung wieder freigegeben.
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

    // Zaehlt die unmittelbar moeglichen Gewinnzuege für ein Symbol.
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

    // Testet eigene Zuege und waehlt einen, nach dem kein gegnerischer Fork bleibt.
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

    // Waehlt gleichverteilt aus den noch freien Feldern.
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
