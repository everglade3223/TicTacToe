namespace TicTacToe;

class AI
{
    Random random = new();
    public (int x, int y) AIMove()
    {
        int x = random.Next(3);
        int y = random.Next(3);
        return (x, y);
    }
}