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
                if(state != null && ValidateGameState(state))
                {
                    Console.WriteLine("Spielstand erfolgreich geladen.");
                    Game gameLoaded = new(state.BoardSize, state.Player1Symbol, state.Player2Symbol);
                    gameLoaded.ContinueGame(state);
                }
                else
                {
                    Console.WriteLine("Kein gültiger Spielstand vorhanden.");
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

    private bool ValidateGameState(GameState state)
    {
        if(state.BoardSize < 3)
        {
            return false;
        }
        if(state.GameBoard == null)
        {
            return false;
        }
        if(state.GameBoard.Length != state.BoardSize)
        {
            return false;
        }
        for (int i = 0; i < state.GameBoard.Length; i++)
        {
            if(state.GameBoard[i] == null)
            {
                return false;
            }
            if(state.GameBoard[i].Length != state.BoardSize)
            {
                return false;
            }
            for (int j = 0; j  < state.BoardSize; j ++)
            {
                if(state.GameBoard[i][j] != ' ' && state.GameBoard[i][j] != state.Player1Symbol && state.GameBoard[i][j] != state.Player2Symbol)
                {
                    return false;
                }   
            }
        }
        if(state.Player1Symbol == state.Player2Symbol)
        {
            return false;
        }
        if(state.Player1Symbol == ' ' || state.Player2Symbol == ' ')
        {
            return false;
        }
        if(state.CurrentPlayer != state.Player1Symbol && state.Player2Symbol != state.CurrentPlayer)
        {
            return false;
        }
        if(state.GameMode != 1 && state.GameMode != 2 && state.GameMode != 3)
        {
            return false;
        }
        if(state.KIDifficulty < 1 || state.KIDifficulty > 3 || state.KIDifficulty2 < 1 || state.KIDifficulty2 > 3)
        {
            return false;
        }
        return true;        
    }
}