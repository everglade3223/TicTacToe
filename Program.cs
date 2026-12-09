namespace TicTacToe
{
    class Program
    {
        static void Main(string[] args)
        {
            AI ai = new();
ai.TestFork4x4();
            Menu start = new();
            start.ShowMenu();
        }
    }
}