namespace TicTacToe;

/// <summary>
/// Aggregiert die Ergebnisse mehrerer AI-Partien.
/// </summary>
public class GameStatistics
{
    /// <summary>
    /// Simuliert 100 AI-Partien mit wechselnder Startposition der AI-Staerken.
    /// </summary>
    /// <param name="difficulty">Schwierigkeitsgrad von AI 1.</param>
    /// <param name="difficulty2">Schwierigkeitsgrad von AI 2.</param>
    /// <returns>Zusammengefasste Siege, Unentschieden und Zugzahlen.</returns>
    public SimulationResult RunSimulation(int difficulty, int difficulty2)
    {
        int winsPlayer1 = 0;
        int winsPlayer2 = 0;
        int draws = 0;
        int totalMoves = 0;

        for (int i = 0; i < 100; i++)
        {
            int currentDifficulty1 = difficulty;
            int currentDifficulty2 = difficulty2;
            Game game = new(3, 'X', 'O');
            // Tauscht alle zwie Partien die AI-Staerken, um den Startvorteil auszugleichen.
            if(i % 2 != 0)
            {
                currentDifficulty1 = difficulty2;
                currentDifficulty2 = difficulty;
            }
            var result = game.RunComputerGame(currentDifficulty1, currentDifficulty2);
            // Abgebrochene Spiele duerfen die Statistik nicht verfaelschen.
            if (!game.IsGameOver)
            {
                throw new InvalidOperationException(
                    "Die KI-Simulation wurde vorzeitig abgebrochen."
                );
            }

            totalMoves += result.Player1Moves + result.Player2Moves;

            if (result.IsDraw)
            {
                draws++;
            }
            else if (result.Winner == result.Player1Symbol)
            {
                if (i % 2 == 0)
                {
                    winsPlayer1++;
                }
                else
                {
                    winsPlayer2++;
                }
            }
            else if (result.Winner == result.Player2Symbol)
            {
                if (i % 2 == 1)
                {
                    winsPlayer1++;
                }
                else
                {
                    winsPlayer2++;
                }
            }
        }

        // Durchschnitt ueber alle 100 simulierten Partien.
        double averageMoves = totalMoves / 100.0;

        return new SimulationResult
        {
            WinsPlayer1 = winsPlayer1,
            WinsPlayer2 = winsPlayer2,
            Draws = draws,
            TotalMoves = totalMoves,
            AverageMoves = averageMoves
        };
    }
}