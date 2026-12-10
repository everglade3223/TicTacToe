using System.Text.Json;

namespace TicTacToe;

class Menu
{
    public void ShowMenu()
    {
        Console.WriteLine("Willkommen zum Spiel Tic Tac Toe!");
        
        while (true)
        {
            Console.WriteLine("Bitte wähle eine der folgenden Optionen:");
            Console.WriteLine("1 - Spieler vs AI");
            Console.WriteLine("2 - 2 Spieler");
            Console.WriteLine("3 - AI vs AI");
            Console.WriteLine("4 - Gespeichertes Spiel fortsetzen.");
            Console.WriteLine("5 - AI-Statistik starten.");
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
                    PlayConsoleGame(gameLoaded, state.GameMode, state.KIDifficulty, state.KIDifficulty2);
                }
                else
                {
                    Console.WriteLine("Kein gültiger Spielstand vorhanden.");
                }
                continue;   
            }
            if(auswahl == "5")
            {
                Console.WriteLine("Wähle zuerst die Schwierigkeit für KI 1 und danach für AI 2."); 
                int difficulty = SelectDifficulty();
                int difficulty2 = SelectDifficulty();
                GameStatistics statistic = new();
                statistic.RunSimulation(difficulty, difficulty2);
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
                Console.WriteLine("Hinweis! Bitte wähle zwei unterschiedliche Spielzeichen. Leerzeichen sind nicht erlaubt.");
                if (char.TryParse(Console.ReadLine(), out player1symbol) && player1symbol != ' ')
                {
                    Console.WriteLine("Wählt bitte nun das 2. Spielersymbol aus.");
                    if(char.TryParse(Console.ReadLine(), out player2symbol) && player1symbol != player2symbol && player2symbol != ' ')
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
                    PlayConsoleGame(game, 1, difficulty2: difficulty);
                    continue;
                }
                case "2":
                    PlayConsoleGame(game, 2);
                    continue;
                case "3":
                {   
                    Console.WriteLine("Wähle zuerst die Schwierigkeit für KI 1 und danach für AI 2."); 
                    int difficulty = SelectDifficulty();
                    int difficulty2 = SelectDifficulty();
                    PlayConsoleGame(game, 3, difficulty, difficulty2);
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
        int countPlayer1 = 0;
        int countPlayer2 = 0;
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
                if(state.GameBoard[i][j] == state.Player1Symbol)
                {
                    countPlayer1++;
                }  
                if(state.GameBoard[i][j] == state.Player2Symbol)
                {
                    countPlayer2++;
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
        if(state.Player1Moves < 0 || state.Player2Moves < 0 || (state.Player1Moves + state.Player2Moves > state.BoardSize * state.BoardSize) || countPlayer1 != state.Player1Moves || countPlayer2 != state.Player2Moves)
        {
            return false;
        }
        return true;        
    }
    private void BoardOutput(Game game)
    {
        for (int i = 0; i < game.BoardSize; i++)
        {
            for (int j = 0; j < game.BoardSize; j++)
            {
                Console.Write($" {game.GetField(i, j)} ");
                if (j != game.BoardSize - 1)
                {
                    Console.Write('|');
                }
            }
            Console.WriteLine();
            if (i != game.BoardSize - 1)
            {
                for (int k = 0; k < game.BoardSize; k++)
                {
                    Console.Write("---");
                    if (k != game.BoardSize - 1)
                    {
                        Console.Write("+");
                    }
                }
                Console.WriteLine();
            }

        }
    }
    private (int x, int y)? PlayerInput()
    {
        while (true)
        {
            Console.WriteLine("Bitte gib deinen nächsten Zug ein (q zum Beenden).");

            string? input = Console.ReadLine();

            if (input == "q")
            {
                return null;
            }

            if (int.TryParse(input, out int x) && int.TryParse(Console.ReadLine(), out int y))
            {
                return (x, y);
            }

            Console.WriteLine("Ungültige Eingabe.");
        }
    }

    private void PlayConsoleGame(Game game, int gameMode, int difficulty = 1, int difficulty2 = 1)
    {
        while (!game.IsGameOver)
        {
            BoardOutput(game);

            bool computerTurn = gameMode switch
            {
                1 => game.CurrentPlayer != game.Player1Symbol,
                2 => false,
                3 => true,
                _ => false
            };

            bool moveSuccessful;

            if (computerTurn)
            {
                int currentDifficulty = game.CurrentPlayer == game.Player1Symbol
                    ? difficulty
                    : difficulty2;

                moveSuccessful = game.MakeComputerMove(currentDifficulty);
            }
            else
            {
                var move = PlayerInput();

                if (move == null)
                {
                    game.SaveGame(gameMode, difficulty, difficulty2);
                    Console.WriteLine("Partie gespeichert und verlassen.");
                    return;
                }

                moveSuccessful = game.MakeMove(move.Value.x, move.Value.y);
            }

            if (!moveSuccessful)
            {
                Console.WriteLine("Ungültiger Spielzug.");
                continue;
            }

            if (!game.IsGameOver)
            {
                game.SaveGame(gameMode, difficulty, difficulty2);
            }
        }

        BoardOutput(game);

        if (game.HasWinner)
        {
            Console.WriteLine($"Spieler {game.CurrentPlayer} hat gewonnen!");
        }
        else
        {
            Console.WriteLine("Unentschieden!");
        }
        File.Delete("savegame.json");
    }
}