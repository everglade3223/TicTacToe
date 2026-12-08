namespace TicTacToe;

class Game()
{
    char[,] board = new char[3, 3];
    char character = 'X';
    bool hasWinner = false;
    AI ai = new();

    public void StartGame(int gameMode, int difficulty = 1, int difficulty2 = 1)
    {
        GameBoardInitializing();
        while (true)
        {
            BoardOutput();
            switch(gameMode)
            {
                case 1:
                    if(character == 'X')
                    {
                        PlayerInput(character);
                    }
                    else
                    {
                        ComputerMove(difficulty);
                    }
                    break;
                case 2:
                    PlayerInput(character);
                    break;
                case 3:
                    if(character == 'X')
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
                break;
            }
            PlayerChange();
        }
    }

    private void ComputerMove(int difficulty)
    {
        while(true)
        {
            var (x, y) = ai.AIMove(board, character, difficulty);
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
                    if(j != 2)
                    {
                        Console.Write('|');
                    }
                }
                Console.WriteLine();
                if (i != 2)
                {
                    Console.WriteLine("---+---+---");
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

    private void PlayerInput(char character)
    {
        while(true)
        {
            Console.WriteLine("Bitte gib deinen nächsten Zug ein.");
            if(int.TryParse(Console.ReadLine(), out int x) && int.TryParse(Console.ReadLine(), out int y))
            {
                if(PlayerMove(x, y, character))
                {
                    break;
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
        if(character == 'X')
        {
            character = 'O';
        }
        else
        {
            character = 'X';
        }
    }

    private bool GameEnd()
    {
        for (int i = 0; i < board.GetLength(0); i++)
        {
            if (board[i, 0] == character && board[i, 1] == character && board[i, 2] == character)
            {
                hasWinner = true;
                return true;
            }
            else if (board[0, i] == character && board[1, i] == character && board[2, i] == character)
            {
                hasWinner = true;
                return true;
            }
        }
        if(board[0, 0] == character && board[1, 1] == character && board[2, 2] == character)
        {
            hasWinner = true;
            return true;
        }
        else if(board[2, 0] == character && board[1, 1] == character && board[0, 2] == character)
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
}