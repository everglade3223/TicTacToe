using System.Text;
using System.Text.Json;

namespace TicTacToe;

/// <summary>
/// Verwaltet den Spielzustand und die Zuege eines Tic-Tac-Toe-Spiels.
/// </summary>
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
    public bool HasWinner => hasWinner;
    public char CurrentPlayer => character;
    private bool isGameOver = false;
    public bool IsGameOver => isGameOver;
    public int BoardSize => board.GetLength(0);

    /// <summary>
    /// Erstellt ein neues Spiel mit leerem Spielfeld.
    /// </summary>
    /// <param name="boardSize">Seitenlaenge des quadratischen Spielfelds.</param>
    /// <param name="player1symbol">Symbol des Startspielers.</param>
    /// <param name="player2symbol">Symbol des zweiten Spielers.</param>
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

    // Ein Sieg beendet die Partie sofort; sonst endet sie erst bei vollem Brett.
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

    // JSON speichert die Brettzeilen als Strings statt als zweidimensionales Array.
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

    // Erstellt einen serialisierbaren Schnappschuss inklusive Spielmodus und Zugzahlen.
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

    /// <summary>
    /// Speichert den aktuellen Spielstand als JSON; Dateifehler werden weitergegeben.
    /// </summary>
    /// <param name="gameMode">Spielmodus der Partie.</param>
    /// <param name="difficulty">Schwierigkeitsgrad von Spieler 1 beziehungsweise der ersten AI.</param>
    /// <param name="difficulty2">Schwierigkeitsgrad von Spieler 2 beziehungsweise der ersteb AI.</param>
    public void SaveGame(int gameMode, int difficulty, int difficulty2)
    {
            var savedGame = CreateGameState(gameMode, difficulty, difficulty2);
            var json = JsonSerializer.Serialize(savedGame);
            File.WriteAllText("savegame.json", json);
    }

    // Stellt Felder, Zugzahlen und den Endzustand aus einem geladenen Spielstand wieder her.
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
        hasWinner = rules.CheckWin(board, player1symbol) || rules.CheckWin(board, player2symbol);
        isGameOver = hasWinner || player1Moves + player2Moves == BoardSize * BoardSize;
    }

    /// <summary>
    /// Stellt einen zuvor validierten Spielstand wieder her.
    /// </summary>
    /// <param name="state">Geladener Spielstand.</param>
    public void ContinueGame(GameState state)
    {
        RestoreGameState(state);
    }

    /// <summary>
    /// Liest das Symbol eines Spielfelds.
    /// </summary>
    /// <param name="x">Zeilenindex.</param>
    /// <param name="y">Spaltenindex.</param>
    /// <returns>Symbol an der angegebenen Position.</returns>
    public char GetField(int x, int y)
    {
        return board[x, y];
    }


    /// <summary>
    /// Versucht, den aktuellen Spielzug auszufuehren.
    /// </summary>
    /// <param name="x">Zeilenindex.</param>
    /// <param name="y">Spaltenindex.</param>
    /// <returns>true bei gueltigem Zug, andernfalls false.</returns>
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

    /// <summary>
    /// Laesst die AI einen Zug ueber die normale Zuglogik ausfuehren.
    /// </summary>
    /// <param name="difficulty">Schwierigkeitsgrad der AI.</param>
    /// <returns>True bei erfolgreichem Zug, andernfalls False.</returns>
    public bool MakeComputerMove(int difficulty)
    {
        if (isGameOver)
        {
            return false;
        }

        var (x, y) = ai.AIMove(board, character, difficulty, player1symbol, player2symbol);

        return MakeMove(x, y);
    }

    /// <summary>
    /// Simuliert eine vollstaendige AI-gegen-AI-Patie.
    /// </summary>
    /// <param name="difficulty1">Schwierigkeitsgrad der ersten AI.</param>
    /// <param name="difficulty2">Schwierigkeitsgrad der zweiten AI.</param>
    /// <returns>Spielergebnis und Zugzahlen.</returns>
    public GameResult RunComputerGame(int difficulty1, int difficulty2)
    {
        while (!IsGameOver)
        {
            int difficulty = CurrentPlayer == player1symbol ? difficulty1 : difficulty2;
            // Abbruch verhindert eine Endlosschleife, falls die AI keinen Zug ausfuehren kann.
            if (!MakeComputerMove(difficulty))
            {
                break;
            }
        }

        return new GameResult
        {
            Player1Symbol = player1symbol,
            Player2Symbol = player2symbol,
            Player1Moves = player1Moves,
            Player2Moves = player2Moves,
            Winner = hasWinner ? character : null,
            IsDraw = !hasWinner && IsGameOver
        };
    }


}