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
/// Verwaltet die WPF-Oberflaeche und leitet Spielzuege an die gemeinsame Spiellogik weiter.
/// </summary>
public partial class MainWindow : Window
{
    // Jede neue Partie erhaehlt eine frische Instanz der gemeinsamen Spiellogik.
    private Game game = new(3, 'X', 'O');
    // Nur der zweite Auswahlwert aktiviert die computergesteuerte Gegenseite.
    private bool IsAgainstAI => GameModeSelection.SelectedIndex == 1;

    /// <summary>
    /// Initialisiert das Fenster und die Sichtbarkeit der Schwierigkeitsauswahl.
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();
        DifficultySelection.Visibility = IsAgainstAI ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>
    /// Verarbeitet einen menschlichen Zug und gegebenfalls den anschliessenden AI-Zug.
    /// </summary>
    private void Field_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button)
        {
            return;
        }
        string name = button.Name;
        // Buttonnamen wie Button12 kodieren Zeile und Spalte an den letzten beiden Stellen.
        int x = name[6] - '0';
        int y = name[7] - '0';
        if (game.MakeMove(x, y))
        {
            // Modus und Schwierigkeit bleiben nach dem ersten gueltigen Zug unveraenderlich.
            GameModeSelection.IsEnabled = false;
            DifficultySelection.IsEnabled = false;
            if (IsAgainstAI && !game.IsGameOver)
            {
                // Die AI verwendet dieselbe Game-Instanz; danach wird das gesamte Brett aktualisiert.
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

    /// <summary>
    /// Startet eine neue Partie und gibt die Einstellungen wieder frei.
    /// </summary>
    private void NewGame_Click(object sender, RoutedEventArgs e)
    {
        game = new Game(3, 'X', 'O');

        UpdateBoard();
        CurrentPlayerText.Text = "Spieler X ist am Zug";
        GameModeSelection.IsEnabled = true;
        DifficultySelection.IsEnabled = true;
    }

    /// <summary>
    /// Zeigt die Schwierigkeitsauswahl nur im Modus Spieler gegen AI.
    /// </summary>
    private void GameModeSelection_Changed(object sender, SelectionChangedEventArgs e)
    {
        // Das Ereignis kann bereits waehren InitializeComponent ausgeloest werden.
        if (DifficultySelection == null)
        {
            return;
        }
        DifficultySelection.Visibility = IsAgainstAI ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>
    /// Uebertraegt den Spielstand und die Symbolfarben auf alle neun Buttons.
    /// </summary>
    private void UpdateBoard()
    {
        for (int i = 0; i < game.BoardSize; i++)
        {
            for (int j = 0; j < game.BoardSize; j++)
            {
                //UniformGrid.Children ist zeilenweise sortiert; daraus folgt der lineare Index.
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