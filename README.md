# TicTacToe

Eine objektorientierte TicTacToe-Konsolenanwendung,
entwickelt mit C# und .NET.

## Funktionen

- Drei Spielmodi:
  - Spieler gegen Spieler
  - Spieler gegen KI
  - KI gegen KI
- Drei KI-Schwierigkeitsgrade (Leicht, Mittel, Schwer)
- KI-Strategien zur Gewinn- und Gabelerkennung
- Dynamische, quadratische Spielfeldgröße (mindestens 3x3)
- Frei wählbare Spielzeichen
- Automatische Erkennung von Sieg und Unentschieden
- Eingabevalidierung
- Spielstände als JSON speichern und fortsetzen
- Automatisches Speichern nach jedem Spielzug
- Spielzugzählung
- KI-Statistik mit 100 simulierten Partien
- Vergleich der KI-Schwierigkeitsgrade

## Projektstruktur

- Program.cs: Einstiegspunkt der Anwendung
- Menu.cs: Menüführung und Spielmodusauswahl
- Game.cs: Spielablauf und Spielfeldverwaltung
- GameRules.cs: Siegprüfung
- AI.cs: KI-Strategien und Spielzugberechnung
- GameState.cs: Datenmodell für gespeicherte Spielstände
- GameResult.cs: Ergebnis einer Partie
- GameStatistics.cs: KI-Simulation und statistische Auswertung

## Anwendung starten

Das Projekt kann über das Terminal gestartet werden:

```bash
dotnet run
```

## Entwicklungsstand

- v1.0: Initialversion mit drei Spielmodi und zufälliger KI
- v2.0: Erweiterte KI, dynamisches Spielfeld und Spielstandverwaltung
- v3.0: Spielzugzählung, KI-Statistiken und Codeverbesserungen