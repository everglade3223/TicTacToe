using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TicTacToe.WPF;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private Game game = new(3, 'X', 'O');
    private bool IsAgainstAI => GameModeSelection.SelectedIndex == 1;
    public MainWindow()
    {
        InitializeComponent();
        DifficultySelection.Visibility = IsAgainstAI ? Visibility.Visible : Visibility.Collapsed;
    }

    private void Field_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button)
        {
            return;
        }
        string name = button.Name;
        int x = name[6] - '0';
        int y = name[7] - '0';
        if (game.MakeMove(x, y))
        {
            GameModeSelection.IsEnabled = false;
            DifficultySelection.IsEnabled = false;
            if (IsAgainstAI && !game.IsGameOver)
            {
                game.MakeComputerMove(DifficultySelection.SelectedIndex + 1);
            }
            UpdateBoard();
            if (!game.IsGameOver)
            {
                CurrentPlayerText.Text = $"{game.CurrentPlayer} ist am Zug"; 
            }
            else
            {
                CurrentPlayerText.Text = game.HasWinner ? $"Spieler {game.CurrentPlayer} hat gewonnen!" : "Unentschieden!";
            }
            if (game.IsGameOver)
            {
                if (game.HasWinner)
                {
                    MessageBox.Show($"Spieler {game.CurrentPlayer} hat gewonnen!");
                }
                else
                {
                    MessageBox.Show("Unentschieden!");
                }
            }
        }
    }

    private void NewGame_Click(object sender, RoutedEventArgs e)
    {
        game = new Game(3, 'X', 'O');

        UpdateBoard();
        CurrentPlayerText.Text = "Spieler X ist am Zug";
        GameModeSelection.IsEnabled = true;
        DifficultySelection.IsEnabled = true;
    }

    private void GameModeSelection_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (DifficultySelection == null)
        {
            return;
        }
        DifficultySelection.Visibility = IsAgainstAI ? Visibility.Visible : Visibility.Collapsed;
    }

    private void UpdateBoard()
    {
        for (int i = 0; i < game.BoardSize; i++)
        {
            for (int j = 0; j < game.BoardSize; j++)
            {
                if (GameBoard.Children[i * game.BoardSize + j] is Button button)
                {
                    char symbol = game.GetField(i, j);

                    button.Content = symbol == ' ' ? "" : symbol.ToString();

                    button.Foreground = symbol == 'X' ? Brushes.DodgerBlue : Brushes.DarkOrange;
                }
            }
        }
    }
}