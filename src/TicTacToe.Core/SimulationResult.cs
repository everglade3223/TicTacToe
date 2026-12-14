namespace TicTacToe;

/// <summary>
/// Aggregiertes Ergebnis einer AI-Simulation.
/// </summary>
public class SimulationResult
{
    public int WinsPlayer1 { get; set; }
    public int WinsPlayer2 { get; set; }
    public int Draws { get; set; }
    public int TotalMoves { get; set; }
    public double AverageMoves { get; set; }
}
