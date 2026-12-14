# TicTacToe

A C# Tic-Tac-Toe learning project featuring both a console application and a Windows Presentation Foundation (WPF) desktop interface. Both applications use the same game logic from a shared class library.

## Features

### WPF desktop application
- Player vs. Player and Player vs. AI
- Three AI difficulty levels: Easy, Medium, Hard
- Turn indicator, win/draw notifications, and a **New Game** button
- Color-coded X and O, with a simple, rounded board design
- Fixed 3×3 board

### Console application
- Player vs. AI, Player vs. Player, and AI vs. AI
- Configurable board size (minimum 3×3) and player symbols
- Three AI difficulty levels, including tactical move selection (see below)
- Save and resume games using JSON
- AI statistics based on 100 simulated games

## AI difficulty levels

- **Easy:** Selects a random available field.
- **Medium:** Looks for immediate winning moves before choosing another available move.
- **Hard:** Adds defensive decisions, including blocking immediate wins and detecting or preventing fork opportunities (multiple simultaneous threats).

The AI is rule-based rather than machine-learning-based. Its hardest level is not claimed to be unbeatable.

## Project structure

```text
TicTacToe/
├── TicTacToe.slnx
└── src/
    ├── TicTacToe.Core/       # Shared rules, game state, AI, validation, statistics
    ├── TicTacToe.Console/    # Console menus and input/output
    └── TicTacToe.WPF/        # Windows desktop UI (XAML)
```

The `TicTacToe.Core` project contains the reusable game logic. The console and WPF projects provide separate user interfaces without duplicating the rules.

## Requirements

- **.NET 11 SDK** to build the current solution
- **Windows** to run the WPF application (the console frontend is not WPF-dependent)
- Visual Studio with .NET desktop development support is recommended for WPF development

## Getting started

Clone the repository and enter the project directory:

```powershell
git clone https://github.com/everglade3223/TicTacToe.git
cd TicTacToe
```

Build the solution:

```powershell
dotnet build
```

Run the WPF application (Windows only):

```powershell
dotnet run --project src/TicTacToe.WPF
```

Or run the console application:

```powershell
dotnet run --project src/TicTacToe.Console
```

## Design notes

- `Game` manages moves, turns, and game-over state.
- `AI` selects computer moves according to difficulty.
- `GameRules` checks winning lines.
- `GameState` and `GameStateValidator` support console save/resume.
- `GameStatistics` and `SimulationResult` aggregate AI simulation results.
- WPF uses the public game methods and read-only properties to update its board.

## Versions

- **v3.0:** Console game with multiple modes, configurable board, JSON saves, and AI statistics.
- **v4.0:** Refactored solution with shared Core, console frontend, and a new WPF desktop interface.

## Screenshots

### Main window

![WPF main window](docs/screenshots/wpf-main.png)

### Player vs. AI

![Player vs. AI gameplay](docs/screenshots/wpf-gameplay.png)

## About

This project was developed as a hands-on C# learning exercise, focusing on object-oriented programming, reusable application logic, Git version control, and desktop UI development.
