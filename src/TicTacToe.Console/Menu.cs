using System.Text.Json;

namespace TicTacToe;

/// <summary>
/// Steuert die Konsolenoberflaeche und leitet Aktionen an die Spiellogik weiter.
/// </summary>
class Menu
{
    /// <summary>
    /// Zeigt das Hauptmenue und verarbeitet die Auswahl des Benutzers.
    /// </summary>
    public void ShowMenu()
    {
        Console.WriteLine("Willkommen zum Spiel Tic Tac Toe!");
        
        while (true)
        {
            Console.WriteLine("Bitte waehle eine der folgenden Optionen:");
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
                GameStateValidator validator = new();
                if (state != null && validator.ValidateGameState(state))
                {
                    Console.WriteLine("Spielstand erfolgreich geladen.");
                    Game gameLoaded = new(state.BoardSize, state.Player1Symbol, state.Player2Symbol);
                    gameLoaded.ContinueGame(state);
                    PlayConsoleGame(gameLoaded, state.GameMode, state.KIDifficulty, state.KIDifficulty2);
                }
                else
                {
                    Console.WriteLine("Kein gueltiger Spielstand vorhanden.");
                }
                continue;   
            }
            if(auswahl == "5")
            {
                Console.WriteLine("Waehle zuerst die Schwierigkeit fuer AI 1 und danach fuer AI 2.");

                int difficulty = SelectDifficulty();
                int difficulty2 = SelectDifficulty();

                GameStatistics statistic = new();

                try
                {
                    SimulationResult result = statistic.RunSimulation(difficulty, difficulty2);

                    Console.WriteLine($"Siege KI 1: {result.WinsPlayer1}");
                    Console.WriteLine($"Siege KI 2: {result.WinsPlayer2}");
                    Console.WriteLine($"Unentschieden: {result.Draws}");
                    Console.WriteLine($"Gesamte Spielzuege: {result.TotalMoves}");
                    Console.WriteLine($"Durchschnittliche Spielzuege: {result.AverageMoves:F2}");
                }
                catch (InvalidOperationException)
                {
                    Console.WriteLine("Fehler bei der KI-Simulation.");
                }

                continue;
            }
            if(auswahl != "1" && auswahl != "2" && auswahl != "3" && auswahl != "4")
            {
                Console.WriteLine("Ungueltige Eingabe! Bitte waehle 0, 1, 2, 3 oder 4.");
                continue;
            }
            Console.WriteLine("Waehle zunaechst die Spielfeldgroeße aus. Sie muss mindestestens 3 betragen.");
            Console.WriteLine("Wie gross soll das Spielfeld sein?");
            if(int.TryParse(Console.ReadLine(), out int gameBoardSize) && gameBoardSize >= 3)
            {
                Console.WriteLine("Waehlt bitte nun das 1. Spielersymbol aus.");
            }
            else
            {
                Console.WriteLine("Ungueltige Spielfeldgroeße! Bitte gib eine Zahl ab 3 ein.");
                continue;
            }
            
            char player1symbol;
            char player2symbol;
            while (true)
            {
                Console.WriteLine("Hinweis! Bitte waehle zwei unterschiedliche Spielzeichen. Leerzeichen sind nicht erlaubt.");
                if (char.TryParse(Console.ReadLine(), out player1symbol) && player1symbol != ' ')
                {
                    Console.WriteLine("Waehlt bitte nun das 2. Spielersymbol aus.");
                    if(char.TryParse(Console.ReadLine(), out player2symbol) && player1symbol != player2symbol && player2symbol != ' ')
                    {
                        break;
                    }
                } 
                Console.WriteLine("Ungueltige Eingabe! Bitte gib zwei unterschiedliche Symbole ein.");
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
                    Console.WriteLine("Waehle zuerst die Schwierigkeit fuer KI 1 und danach fuer AI 2."); 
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
            Console.WriteLine("Waehle nun die Schwierigkeit der AI aus.");
            Console.WriteLine("1 - Leicht");
            Console.WriteLine("2 - Mittel");
            Console.WriteLine("3 - Schwer");
            if(int.TryParse(Console.ReadLine(), out int difficulty) && (difficulty == 1 || difficulty == 2 || difficulty == 3))
            {
                return difficulty;
            }
            Console.WriteLine("Ungueltiger Schwierigkeitsgrad! Bitte waehle 1, 2 oder 3.");
        }
    }

    // Liest einen gespeicherten Spielstand; Dateifehler werden hier für die Konsole behandelt.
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
            Console.WriteLine("Der gespeicherte Spielstand ist beschaedigt.");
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

    // Stellt den aktuellen Spielstand als Raster in der Konsole dar.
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

    // Gibt bei q null zurueck, damit die laufende Partie gespeichert werden kann.
    private (int x, int y)? PlayerInput()
    {
        while (true)
        {
            Console.WriteLine("Bitte gib deinen naechsten Zug ein (q zum Beenden).");

            string? input = Console.ReadLine();

            if (input == "q")
            {
                return null;
            }

            if (int.TryParse(input, out int x) && int.TryParse(Console.ReadLine(), out int y))
            {
                return (x, y);
            }

            Console.WriteLine("Ungueltige Eingabe.");
        }
    }

    // Steuert Eingaben und Ausgaben; die eigentlichen Spielzuege verarbeitet Game.
    private void PlayConsoleGame(Game game, int gameMode, int difficulty = 1, int difficulty2 = 1)
    {
        while (!game.IsGameOver)
        {
            BoardOutput(game);
            // Modus 1: AI spielt als zweiter Spieler; Modus 3: beide Seiten sind AI.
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
                    try
                    {
                        game.SaveGame(gameMode, difficulty, difficulty2);
                        Console.WriteLine("Partie gespeichert und verlassen.");
                    }
                    catch (IOException)
                    {
                        Console.WriteLine("Fehler beim Speichern des Spielstands.");
                    }
                    catch (UnauthorizedAccessException)
                    {
                        Console.WriteLine("Keine Berechtigung zum Speichern des Spielstands.");
                    }

                    return;
                }

                moveSuccessful = game.MakeMove(move.Value.x, move.Value.y);
            }
            // Ungueltige menschliche Zuege duerfen wiederholt werden; AI-Fehler beenden die Partie.
            if (!moveSuccessful)
            {
                if (computerTurn)
                {
                    Console.WriteLine("Die AI konnte keinen gueltigen Zug ausfuehren.");
                    return;
                }

                Console.WriteLine("Ungueltiger Spielzug.");
                continue;
            }

            if (!game.IsGameOver)
            {
                try
                {
                    game.SaveGame(gameMode, difficulty, difficulty2);
                }
                catch (IOException)
                {
                    Console.WriteLine("Fehler beim automatischen Speichern.");
                }
                catch (UnauthorizedAccessException)
                {
                    Console.WriteLine("Keine Berechtigung zum automatischen Speichern.");
                }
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
        try
        {
            File.Delete("savegame.json");
        }
        catch (IOException)
        {
            Console.WriteLine("Fehler beim Loeschen des Spielstands.");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Keine Berechtigung zum Loeschen des Spielstands.");
        }
    }
}