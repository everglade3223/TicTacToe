namespace TicTacToe;

class Menu
{
    public void ShowMenu()
    {
        Console.WriteLine("Willkommen zum Spiel Tic Tac Toe!");
        Console.WriteLine("Du hast die Wahl zwischen 3 Spielmodi. Bitte wähle nun einen davon aus!");

        while (true)
        {
            Game game = new();
            Console.WriteLine("1 - Spieler vs KI");
            Console.WriteLine("2 - 2 Spieler");
            Console.WriteLine("3 - KI vs KI");
            Console.WriteLine("0 - Beendet die Anwendung");
            string? auswahl = Console.ReadLine();

            switch (auswahl)
            {
                case "0":
                    return;

                case "1":
                    game.StartGame(1);
                    continue;
                    
                case "2":
                    game.StartGame(2);
                    continue;

                case "3":
                    game.StartGame(3);
                    continue;
                
                default:
                    Console.WriteLine("Ungültige Eingabe! Bitte wähle 0, 1, 2 oder 3.");
                    continue;
            }
        }
    }
}