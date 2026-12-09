using System.Text.Json;

namespace TicTacToe;

class Menu
{
    public void ShowMenu()
    {
        Console.WriteLine("Willkommen zum Spiel Tic Tac Toe!");
        
        while (true)
        {
            Console.WriteLine("Du hast die Wahl zwischen 3 Spielmodi. Bitte wähle nun einen davon aus!");
            Console.WriteLine("1 - Spieler vs KI");
            Console.WriteLine("2 - 2 Spieler");
            Console.WriteLine("3 - KI vs KI");
            Console.WriteLine("4 - Gespeichertes Spiel fortsetzen.");
            Console.WriteLine("0 - Beendet die Anwendung");
            string? auswahl = Console.ReadLine();
            if(auswahl == "0")
            {
                return;
            }
            if(auswahl == "4")
            {
                GameState? state = LoadGame();
                if(state != null)
                {
                    Console.WriteLine("Spielstand erfolgreich geladen.");
                    Game gameLoaded = new(state.BoardSize, state.Player1Symbol, state.Player2Symbol);
                    gameLoaded.ContinueGame(state);
                }
                else
                {
                    Console.WriteLine("Es konnte kein Spielstand geladen werden, da keiner existiert.");
                }
                continue;   
            }
            if(auswahl != "1" && auswahl != "2" && auswahl != "3" && auswahl != "4")
            {
                Console.WriteLine("Ungültige Eingabe! Bitte wähle 0, 1, 2, 3 oder 4.");
                continue;
            }
            Console.WriteLine("Wähle zunächst die Spielfeldgröße aus. Sie muss mindestestens 3 betragen.");
            Console.WriteLine("Wie groß soll das Spielfeld sein?");
            if(int.TryParse(Console.ReadLine(), out int gameBoardSize) && gameBoardSize >= 3)
            {
                Console.WriteLine("Wählt bitte nun das 1. Spielersymbol aus.");
            }
            else
            {
                Console.WriteLine("Ungültige Spielfeldgröße! Bitte gib eine Zahl ab 3 ein.");
                continue;
            }
            
            char player1symbol;
            char player2symbol;
            while (true)
            {
                Console.WriteLine("Hinweis! Es darf nicht 2-mal das gleiche Symbol benutzt werden");
                if (char.TryParse(Console.ReadLine(), out player1symbol))
                {
                    Console.WriteLine("Wählt bitte nun das 2. Spielersymbol aus.");
                    if(char.TryParse(Console.ReadLine(), out player2symbol) && player1symbol != player2symbol)
                    {
                        break;
                    }
                } 
                Console.WriteLine("Ungültige Eingabe! Bitte gib zwei unterschiedliche Symbole ein.");
            }
    
            Game game = new(gameBoardSize, player1symbol, player2symbol);
            switch (auswahl)
            {
                
                case "1":
                {
                    int difficulty = SelectDifficulty();
                    game.StartGame(1, true, difficulty);
                    continue;
                }
                case "2":
                    game.StartGame(2, true);
                    continue;
                case "3":
                {    
                    int difficulty = SelectDifficulty();
                    int difficulty2 = SelectDifficulty();
                    game.StartGame(3, true, difficulty, difficulty2);
                    continue;
                }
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
    
        private GameState? LoadGame()
        {
            if (!File.Exists("savegame.json"))
            {
                return null;
            }
            try
            {
                var json = File.ReadAllText("savegame.json");
                return JsonSerializer.Deserialize<GameState>(json);
            }
            catch(JsonException)
            {
                Console.WriteLine("Der gespeicherte Spielstand ist beschädigt.");
                return null;  
            }
            catch (IOException)
            {
                Console.WriteLine("Fehler beim Lesen des Spielstands.");
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Keine Berechtigung zum Lesen des Spielstands.");
                return null;
            }            
        }
}