namespace TicTacToe;

class Menu
{
    public void ShowMenu()
    {
        Console.WriteLine("Willkommen zum Spiel Tic Tac Toe!");
        Console.WriteLine("Wähle zunächst die Spielfeldgröße aus. Sie muss mindestestens 3 beragen.");

        while (true)
        {
            Console.WriteLine("Wie groß soll das Spielfeld sein?");
            if(int.TryParse(Console.ReadLine(), out int gameBoardSize) && gameBoardSize >= 3)
            {
                Console.WriteLine("Du hast die Wahl zwischen 3 Spielmodi. Bitte wähle nun einen davon aus!");
            }
            else
            {
                Console.WriteLine("Ungültige Spielfeldgröße! Bitte gib eine Zahl ab 3 ein.");
                continue;
            }
            Game game = new(gameBoardSize);
            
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
                {
                    int difficulty = SelectDifficulty();
                    game.StartGame(1, difficulty);
                    continue;
                }
                case "2":
                    game.StartGame(2);
                    continue;
                case "3":
                {    
                    int difficulty = SelectDifficulty();
                    int difficulty2 = SelectDifficulty();
                    game.StartGame(3, difficulty, difficulty2);
                    continue;
                }
                default:
                    Console.WriteLine("Ungültige Eingabe! Bitte wähle 0, 1, 2 oder 3.");
                    continue;
            }
        }
    }

    private int SelectDifficulty()
    {
        while (true)
        {
            Console.WriteLine("Wähle nun die Schwierigkeit der AI aus.");
            Console.WriteLine("1 - Leicht");
            Console.WriteLine("2 - Mittel");
            Console.WriteLine("3 - Schwer");
            if(int.TryParse(Console.ReadLine(), out int difficulty) && (difficulty == 1 || difficulty == 2 || difficulty == 3))
            {
                return difficulty;
            }
            Console.WriteLine("Ungültiger Schwierigkeitsgrad! Bitte wähle 1, 2 oder 3.");
        }
    }
}