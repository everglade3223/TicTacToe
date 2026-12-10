using System.Text;
using System.Text.Json;

namespace TicTacToe;

class Game
{
    private readonly char player1symbol;
    private readonly char player2symbol;
    private readonly char[,] board;
    private char character;
    private bool hasWinner = false;
    private int player1Moves = 0;
    private int player2Moves = 0;
    private readonly AI ai = new();
    private readonly GameRules rules = new();
    public Game(int boardSize, char player1symbol, char player2symbol)
    {
        this.player1symbol = player1symbol;
        this.player2symbol = player2symbol;
        character = player1symbol;
        board = new char[boardSize, boardSize];
    }
    public GameResult? StartGame(int gameMode, bool newGame, int difficulty = 1, int difficulty2 = 1, bool simulation = false)
    {
        if (newGame)
        {
            GameBoardInitializing();    
        }
        
        while (true)
        {
            if(!simulation)
            {
                BoardOutput();
            }
            switch(gameMode)
            {
                case 1:
                    if(character == player1symbol)
                    {
                        if(!PlayerInput(character))
                        {
                            SaveGame(gameMode, difficulty, difficulty2);
                            return null;
                        }
                    }
                    else
                    {
                        ComputerMove(difficulty);
                    }
                    break;
                case 2:
                    if(!PlayerInput(character))
                    {
                        SaveGame(gameMode, difficulty, difficulty2);
                        return null;
                    }
                    break;
                case 3:
                    if(character == player1symbol)
                    {
                        ComputerMove(difficulty);
                    }
                    else
                    {
                        ComputerMove(difficulty2);
                    }
                    break;
                default:
                    Console.WriteLine("Falscher Spielmodus ausgewählt!");
                    return null;
            }            
            if(player1symbol == character)
            {
                player1Moves++;
            }
            else
            {
                player2Moves++;
            }
            if (GameEnd())
            {
                if (!simulation)
                {
                    BoardOutput();
                    if (hasWinner)
                    {
                        Console.WriteLine($"Spieler {character} hat gewonnen.");
                        if(player1symbol == character)
                        {
                            Console.WriteLine($"Spieler {character} hat nach {player1Moves} Züge gewonnen.");
                        }
                        else
                        {
                            Console.WriteLine($"Spieler {character} hat nach {player2Moves} Züge gewonnen.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Unentschieden! Alle Felder sind belegt.");
                    }
                    File.Delete("savegame.json");  
                }
                GameResult gameResult = new()
                {
                    Player1Symbol = player1symbol,
                    Player2Symbol = player2symbol,
                    Player1Moves = player1Moves,
                    Player2Moves = player2Moves,
                    Winner = hasWinner ? character : null,
                    IsDraw = !hasWinner
                };
                return gameResult;
            }
            PlayerChange();
            if (!simulation)
            {
                SaveGame(gameMode, difficulty, difficulty2);
            }
        }
    }

    private void ComputerMove(int difficulty)
    {
        while(true)
        {
            var (x, y) = ai.AIMove(board, character, difficulty, player1symbol, player2symbol);
            if(PlayerMove(x, y, character))
            {
                break;
            }
            
        }
    }

    private void GameBoardInitializing()
    {
        
        for (int i = 0; i < board.GetLength(0); i++)
        {
                for (int j = 0; j < board.GetLength(1); j++)
                {
                    board[i, j] = ' ';
                }
        }
    }

    private void BoardOutput()
    {
        for (int i = 0; i < board.GetLength(0); i++)
        {
                for (int j = 0; j < board.GetLength(1); j++)
                {
                    Console.Write($" {board[i, j]} ");
                    if(j != board.GetLength(1) - 1)
                    {
                        Console.Write('|');
                    }
                }
                Console.WriteLine();
                if (i != board.GetLength(0) - 1)
                {
                    for(int k = 0; k < board.GetLength(1); k++)
                    {
                        Console.Write("---");
                        if(k != board.GetLength(1) - 1)
                        {
                            Console.Write("+");
                        }
                    }
                    Console.WriteLine();
                }
                
        }
    }

    private bool PlayerMove(int x, int y, char character)
    {
        if (x >= 0 && x < board.GetLength(0) && y >= 0 && y < board.GetLength(1) && board[x, y] == ' ')
        {
            board[x, y] = character;
            return true;
        }
        else
        {
            return false;
        }
    }

    private bool PlayerInput(char character)
    {
        while(true)
        {
            Console.WriteLine("Bitte gib deinen nächsten Zug ein.");
            string? quit = Console.ReadLine();
            if(quit == "q")
            {
                return false;
            }
            if(int.TryParse(quit, out int x) && int.TryParse(Console.ReadLine(), out int y))
            {
                if(PlayerMove(x, y, character))
                {
                    return true;
                }
                else
                {
                    Console.WriteLine($"Dein Zug {x} {y} war ungültig.");
                }
            }
            else
            {
                Console.WriteLine("Bitte gib einen gültigen Zug ein.");
            }
        }
    }

    private void PlayerChange()
    {
        if(character == player1symbol)
        {
            character = player2symbol;
        }
        else
        {
            character = player1symbol;
        }
    }

    private bool GameEnd()
    {
        if(rules.CheckWin(board, character))
        {
            hasWinner = true;
            return true;
        }
        for (int i = 0; i < board.GetLength(0); i++)
        {
            for (int j = 0; j < board.GetLength(1); j++)
            {
                if(board[i,j] == ' ')
                {
                    return false;
                }
            }
        }
        return true;
    }

    private string[] ConvertBoard()
    {
        string[] convertedBoard = new string[board.GetLength(0)];
        for (int i = 0; i < convertedBoard.GetLength(0); i++)
        {
            StringBuilder row = new();
            for (int j = 0; j < board.GetLength(1); j++)
            {
                row.Append(board[i, j]);
            }
            convertedBoard[i] = row.ToString();
        }
        return convertedBoard;
    }

    private GameState CreateGameState(int gameMode, int difficulty, int difficulty2)
    {
        GameState state = new()
        {
            BoardSize = board.GetLength(0),
            GameBoard = ConvertBoard(),
            CurrentPlayer = character,
            Player1Symbol = player1symbol,
            Player2Symbol = player2symbol,
            GameMode = gameMode,
            KIDifficulty = difficulty,
            KIDifficulty2 = difficulty2,
            Player1Moves = player1Moves,
            Player2Moves = player2Moves
        };
        return state;        
    }

    private void SaveGame(int gameMode, int difficulty, int difficulty2)
    {
        try
        {
            var savedGame = CreateGameState(gameMode, difficulty, difficulty2);
            var json = JsonSerializer.Serialize(savedGame);
            File.WriteAllText("savegame.json", json);
        }
        catch (IOException)
        {
            Console.WriteLine("Fehler beim Speichern des Spielstands.");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Keine Berechtigung zum Speichern des Spielstands.");
        }
    }

    private void RestoreGameState(GameState state)
    {
        player1Moves = state.Player1Moves;
        player2Moves = state.Player2Moves;
        character = state.CurrentPlayer;
        for (int i = 0; i < board.GetLength(0); i++)
        {
            for (int j = 0; j < board.GetLength(1); j++)
            {
                board[i, j] = state.GameBoard[i][j];
            }
        }
    }

    public void ContinueGame(GameState state)
    {
        RestoreGameState(state);
        StartGame(state.GameMode, false, state.KIDifficulty, state.KIDifficulty2);
    }
}