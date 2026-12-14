namespace TicTacToe;

/// <summary>
/// Serialisierbarer Zustand zum Speichern und Fortsetzen einer Partie.
/// </summary>
public class GameState
{
    public int GameMode{ get; set; }

    public int BoardSize{ get; set; }

    public string[] GameBoard{ get; set; } = [];

    public char CurrentPlayer{ get; set; }

    public char Player1Symbol{ get; set; }

    public char Player2Symbol{ get; set; }

    public int KIDifficulty{ get; set; }

    public int KIDifficulty2{ get; set; }

    public int Player1Moves{ get; set; }

    public int Player2Moves{ get; set; }
}