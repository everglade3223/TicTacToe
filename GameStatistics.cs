namespace TicTacToe;

class GameStatistics
{
    public void RunSimulation(int difficulty, int difficulty2)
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
            if(i % 2 != 0)
            {
                currentDifficulty1 = difficulty2;
                currentDifficulty2 = difficulty;
            }
            var result = game.StartGame(3, true, currentDifficulty1, currentDifficulty2, true);
            if(result != null)
            {
                totalMoves += result.Player1Moves + result.Player2Moves;
            }
            if(result != null && result.IsDraw)
            {
                draws++;
            }
            else if(result != null && result.Winner == result.Player1Symbol)
            {
                if(i % 2 == 0)
                {
                    winsPlayer1++;
                }
                else
                {
                    winsPlayer2++;
                }
            }
            else if(result != null && result.Winner == result.Player2Symbol)
            {
                if(i % 2 == 1)
                {
                    winsPlayer1++;
                }
                else
                {
                    winsPlayer2++;
                }
            }
        }
        double averageMoves = totalMoves / 100.0;
        Console.WriteLine($"Anzahl der Siege der AI 1 ({GetDifficultyName(difficulty)}): {winsPlayer1}");
        Console.WriteLine($"Anzahl der Siege der AI 2 ({GetDifficultyName(difficulty2)}): {winsPlayer2}");
        Console.WriteLine($"Anzahl der Unentschieden: {draws}");
        Console.WriteLine($"Insgesamt wurden {totalMoves} Züge getätigt.");
        Console.WriteLine($"Durchschnittliche Züge pro Spiel: {averageMoves}");
    }

    private string GetDifficultyName(int difficulty)
    {
        return difficulty switch
        {
            1 => "Leicht",
            2 => "Mittel",
            3 => "Schwer",
            _ => "Unbekannter Wert"
        };
    }
}