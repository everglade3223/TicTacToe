namespace TicTacToe;

/// <summary>
/// Enthaelt die Gewinnregeln fuer das quadratische Spielfeld.
/// </summary>
public class GameRules
{
    /// <summary>
    /// Prueft Reihen, Spalten und Diagonalen auf einen Sieg.
    /// </summary>
    /// <param name="board">Zu pruefendes Spielfeld.</param>
    /// <param name="character">Symbol, dessen Sieg geprueft wird.</param>
    /// <returns>True, wenn das Symbol eine vollstaendige Gewinnlinie bildet.</returns>
    public bool CheckWin(char[,] board, char character)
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
}
