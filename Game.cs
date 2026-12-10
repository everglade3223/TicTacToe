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
    private readonly AI ai = new();
    public Game(int boardSize, char player1symbol, char player2symbol)
    {
        this.player1symbol = player1symbol;
        this.player2symbol = player2symbol;
        character = player1symbol;
        board = new char[boardSize, boardSize];
    }
    public void StartGame(int gameMode, bool newGame, int difficulty = 1, int difficulty2 = 1)
    {
        if (newGame)
        {
            GameBoardInitializing();    
        }
        
        while (true)
        {
            BoardOutput();
            switch(gameMode)
            {
                case 1:
                    if(character == player1symbol)
                    {
                        if(!PlayerInput(character))
                        {
                            SaveGame(gameMode, difficulty, difficulty2);
                            return;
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
                        return;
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
                    return;
            }
            if (GameEnd())
            {
                BoardOutput();
                if (hasWinner)
                {
                    Console.WriteLine($"Spieler {character} hat gewonnen.");
                }
                else
                {
                    Console.WriteLine("Unentschieden! Alle Felder sind belegt.");
                }
                File.Delete("savegame.json");
                break;
            }
            PlayerChange();
            SaveGame(gameMode, difficulty, difficulty2);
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
        for (int i = 0; i < board.GetLength(0); i++)
        {
            int countHorizontal = 0;
            int countVertical = 0;

            for(int j = 0; j < board.GetLength(1); j++)
            {
                if (board[i, j] == character)
                {
                    countHorizontal++;
                }
                if(board[j, i] == character)
                {
                    countVertical++;
                }
            }
            if(countHorizontal == board.GetLength(1) || countVertical == board.GetLength(0))
            {
                hasWinner = true;
                return true;
            }
        }
        int countDiagonalLefttoRight = 0;
        int countDiagonalRighttoLeft = 0;
        for (int i = 0; i < board.GetLength(1); i++)
        {
            if(board[i, i] == character)
            {
                countDiagonalLefttoRight++;
            }
            if(board[i, board.GetLength(1) - 1 - i] == character)
            {
                countDiagonalRighttoLeft++;
            }
        }
        if(countDiagonalLefttoRight == board.GetLength(0) || countDiagonalRighttoLeft == board.GetLength(0))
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
            KIDifficulty2 = difficulty2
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