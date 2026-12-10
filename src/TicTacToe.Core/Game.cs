using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace TicTacToe;

public class Game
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
    public char Player1Symbol => player1symbol;
    public Game(int boardSize, char player1symbol, char player2symbol)
    {
        this.player1symbol = player1symbol;
        this.player2symbol = player2symbol;
        character = player1symbol;
        board = new char[boardSize, boardSize];
        GameBoardInitializing();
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
            isGameOver = true;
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
        isGameOver = true;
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

    public void SaveGame(int gameMode, int difficulty, int difficulty2)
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
    }

    public char GetField(int x, int y)
    {
        return board[x, y];
    }

    public int BoardSize => board.GetLength(0);

    public bool MakeMove(int x, int y)
    {
        if(isGameOver)
        {
            return false;
        }
        if (!PlayerMove(x, y, character))
        {
            return false;
        }
        else
        {
            if (character == player1symbol)
            {
                player1Moves++;
            }
            else
            {
                player2Moves++;
            }

        } 
        if (GameEnd())
        {
            return true;
        }
        PlayerChange();
        return true;
    }

    public bool MakeComputerMove(int difficulty)
    {
        if (isGameOver)
        {
            return false;
        }

        var (x, y) = ai.AIMove(board, character, difficulty, player1symbol, player2symbol);

        return MakeMove(x, y);
    }

    public bool HasWinner => hasWinner;
    public char CurrentPlayer => character;
    
    private bool isGameOver = false;

    public bool IsGameOver => isGameOver;

    public GameResult RunComputerGame(int difficulty1, int difficulty2)
    {
        while (!IsGameOver)
        {
            int difficulty = CurrentPlayer == player1symbol
                ? difficulty1
                : difficulty2;

            MakeComputerMove(difficulty);
        }

        return new GameResult
        {
            Player1Symbol = player1symbol,
            Player2Symbol = player2symbol,
            Player1Moves = player1Moves,
            Player2Moves = player2Moves,
            Winner = hasWinner ? character : null,
            IsDraw = !hasWinner
        };
    }


}