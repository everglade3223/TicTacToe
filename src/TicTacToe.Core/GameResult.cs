namespace TicTacToe;

public class GameResult
{
    public char Player1Symbol{ get; set; }

    public char Player2Symbol{ get; set; }

    public int Player1Moves{ get; set; }
    
    public int Player2Moves{ get; set; }

    public char? Winner{ get; set; }

    public bool IsDraw{ get; set; }
}