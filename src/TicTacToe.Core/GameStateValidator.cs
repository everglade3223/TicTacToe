namespace TicTacToe;

/// <summary>
/// Prueft gespeicherte Spielstaende vor dem Fortsetzen.
/// </summary>
public class GameStateValidator
{
    /// <summary>
    /// Prueft, ob ein gespeicherter Spielstand als laufende Partie fortgesetzt werden darf.
    /// </summary>
    /// <param name="state">Zu pruefender Spielstand.</param>
    /// <returns>True nur fuer einen plausiblen, noch laufenden Spielstand.</returns>
    public bool ValidateGameState(GameState state)
    {
        if (state.BoardSize < 3 ||
            state.GameBoard == null ||
            state.GameBoard.Length != state.BoardSize)
        {
            return false;
        }

        if (state.Player1Symbol == state.Player2Symbol ||
            state.Player1Symbol == ' ' ||
            state.Player2Symbol == ' ')
        {
            return false;
        }

        if (state.CurrentPlayer != state.Player1Symbol &&
            state.CurrentPlayer != state.Player2Symbol)
        {
            return false;
        }

        if (state.GameMode < 1 || state.GameMode > 3)
        {
            return false;
        }

        if (state.KIDifficulty < 1 || state.KIDifficulty > 3 ||
            state.KIDifficulty2 < 1 || state.KIDifficulty2 > 3)
        {
            return false;
        }
        // Zeichen auf dem Brett und gespeicherte Zugzahlen muessen uebereinstimmen.
        int countPlayer1 = 0;
        int countPlayer2 = 0;

        char[,] board = new char[state.BoardSize, state.BoardSize];

        for (int i = 0; i < state.BoardSize; i++)
        {
            if (state.GameBoard[i] == null ||
                state.GameBoard[i].Length != state.BoardSize)
            {
                return false;
            }

            for (int j = 0; j < state.BoardSize; j++)
            {
                char field = state.GameBoard[i][j];

                if (field != ' ' &&
                    field != state.Player1Symbol &&
                    field != state.Player2Symbol)
                {
                    return false;
                }

                if (field == state.Player1Symbol)
                    countPlayer1++;

                if (field == state.Player2Symbol)
                    countPlayer2++;

                board[i, j] = field;
            }
        }

        if (state.Player1Moves < 0 ||
            state.Player2Moves < 0 ||
            countPlayer1 != state.Player1Moves ||
            countPlayer2 != state.Player2Moves)
        {
            return false;
        }

        if (state.Player1Moves < state.Player2Moves ||
            state.Player1Moves > state.Player2Moves + 1)
        {
            return false;
        }
        // Bereits beendete Partien werden nicht als fortsetzbar akzeptiert.
        GameRules rules = new();

        if (rules.CheckWin(board, state.Player1Symbol) ||
            rules.CheckWin(board, state.Player2Symbol) ||
            state.Player1Moves + state.Player2Moves ==
            state.BoardSize * state.BoardSize)
        {
            return false;
        }
        // Gleiche Zugzahlen bedeuten: Spieler 1 ist als Naechstes am Zug.
        if (state.Player1Moves == state.Player2Moves &&
            state.CurrentPlayer != state.Player1Symbol)
        {
            return false;
        }

        if (state.Player1Moves > state.Player2Moves &&
            state.CurrentPlayer != state.Player2Symbol)
        {
            return false;
        }

        return true;
    }
}
