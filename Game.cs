namespace TicTacToe;

class Game(int boardSize, char player1symbol, char player2symbol)
{
    char[,] board = new char[boardSize, boardSize];
    char character = player1symbol;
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
                    if(character == player1symbol)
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
                break;
            }
            PlayerChange();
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
                    if(j != boardSize - 1)
                    {
                        Console.Write('|');
                    }
                }
                Console.WriteLine();
                if (i != boardSize - 1)
                {
                    for(int k = 0; k < board.GetLength(1); k++)
                    {
                        Console.Write("---");
                        if(k != boardSize - 1)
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
            if(countHorizontal == boardSize || countVertical == boardSize)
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
            if(board[i, boardSize - 1 - i] == character)
            {
                countDiagonalRighttoLeft++;
            }
        }
        if(countDiagonalLefttoRight == boardSize || countDiagonalRighttoLeft == boardSize)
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