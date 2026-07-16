using ConsoleGameCollection.Games;
using ConsoleGameCollection.Helpers;

namespace ConsoleGameCollection;

public class Program
{
    private const int MenuCardWidth = 37;

    private static readonly string[] ArcadeLogo =
    {
        @"  ____ ___  _   _ ____   ___  _     _____    ____    _    __  __ _____ ____ ",
        @" / ___/ _ \| \ | / ___| / _ \| |   | ____|  / ___|  / \  |  \/  | ____/ ___|",
        @"| |  | | | |  \| \___ \| | | | |   |  _|   | |  _  / _ \ | |\/| |  _| \___ \",
        @"| |__| |_| | |\  |___) | |_| | |___| |___  | |_| |/ ___ \| |  | | |___ ___) |",
        @" \____\___/|_| \_|____/ \___/|_____|_____|  \____/_/   \_\_|  |_|_____|____/"
    };

    public static void Main()
    {
        Console.Title = "Console Game Collection";

        while (true)
        {
            ShowMainMenu();

            string choice = ConsoleHelper.ReadChoice("Enter your choice: ", new[] { "1", "2", "3", "4", "5" });

            if (choice == "5")
            {
                break;
            }

            switch (choice)
            {
                case "1":
                    PlayWithReplayMenu("Tic-Tac-Toe", new TicTacToeGame().Play);
                    break;
                case "2":
                    PlayWithReplayMenu("Hangman", new HangmanGame().Play);
                    break;
                case "3":
                    PlayWithReplayMenu("Blackjack", new BlackjackGame().Play);
                    break;
                case "4":
                    PlayWithReplayMenu("Tetris", new TetrisGame().Play);
                    break;
            }
        }

        ShowGoodbye();
    }

    private static void PlayWithReplayMenu(string gameName, Action playGame)
    {
        while (true)
        {
            playGame();
            ShowReplayMenu(gameName);

            string choice = ConsoleHelper.ReadChoice("Enter your choice: ", new[] { "1", "2" });
            if (choice != "1")
            {
                break;
            }
        }
    }

    private static void ShowMainMenu()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.SetCursorVisible(true);

        // The menu is hand-drawn on purpose, so it still feels like a console game.
        ConsoleHelper.WriteFrameEdge('#', ConsoleColor.DarkYellow);
        ConsoleHelper.WriteLineColor(" .       +            *          .          +             *          .", ConsoleColor.Cyan);
        ConsoleHelper.WriteLineColor("      *        .             +        .             *          +      ", ConsoleColor.DarkCyan);
        Console.WriteLine();

        foreach (string logoLine in ArcadeLogo)
        {
            ConsoleHelper.WriteCentered(logoLine, ConsoleColor.DarkGray);
        }

        Console.WriteLine();
        ConsoleHelper.WriteCentered("G A M E   M E N U", ConsoleColor.Cyan);
        Console.WriteLine();

        DrawMenuCardRow(
            new[]
            {
                "[1] TIC-TAC-TOE",
                "",
                "    X | O | X",
                "   ---+---+---",
                "    O | X | 6",
                "",
                "Two-player grid duel"
            },
            ConsoleColor.Green,
            new[]
            {
                "[2] HANGMAN",
                "",
                "      +---+",
                "      O   |",
                "     /|\\  |",
                "",
                "Guess before the rope wins"
            },
            ConsoleColor.Yellow);

        DrawMenuCardRow(
            new[]
            {
                "[3] BLACKJACK",
                "",
                "   .------. .------.",
                "   |A    H| |K    S|",
                "   '------' '------'",
                "",
                "Hit, stand, beat 21"
            },
            ConsoleColor.Red,
            new[]
            {
                "[4] TETRIS",
                "",
                "       [][]",
                "     [][][]",
                "   [][]  [][]",
                "",
                "Rotate blocks, clear lines"
            },
            ConsoleColor.Magenta);

        Console.WriteLine();
        ConsoleHelper.WriteCentered("[5] EXIT", ConsoleColor.DarkGray);
        ConsoleHelper.WriteLineColor(@"____/\____      /\___/\____/\___       ____/\____        /\____/\____", ConsoleColor.Green);
        ConsoleHelper.WriteLineColor(@"        \______/          \____/ \_____/       \________/           ", ConsoleColor.DarkGreen);
        ConsoleHelper.WriteFrameEdge('#', ConsoleColor.DarkYellow);
        Console.WriteLine();
    }

    private static void ShowReplayMenu(string gameName)
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.WritePanel(
            $"{gameName} Menu",
            new[]
            {
                "   .----------------------------.",
                "   |  [1] Replay this game      |",
                "   |  [2] Return to main menu   |",
                "   '----------------------------'",
                "",
                "Choose where the cabinet takes you next."
            },
            ConsoleColor.DarkCyan,
            ConsoleColor.Gray);
        Console.WriteLine();
    }

    private static void ShowGoodbye()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.WriteFrameEdge('#', ConsoleColor.DarkYellow);
        ConsoleHelper.WriteCentered("THANKS FOR PLAYING", ConsoleColor.Cyan);
        ConsoleHelper.WriteCentered(@"    *        .       +      GAME OVER      +       .        *", ConsoleColor.DarkCyan);
        ConsoleHelper.WriteCentered(@"____/\____/\___________/\____/\___________/\____/\____", ConsoleColor.Green);
        ConsoleHelper.WriteFrameEdge('#', ConsoleColor.DarkYellow);
    }

    private static void DrawMenuCardRow(
        string[] leftLines,
        ConsoleColor leftColor,
        string[] rightLines,
        ConsoleColor rightColor)
    {
        string border = "+" + new string('-', MenuCardWidth - 2) + "+";

        ConsoleHelper.WriteColor(border, ConsoleColor.DarkCyan);
        Console.Write("  ");
        ConsoleHelper.WriteLineColor(border, ConsoleColor.DarkCyan);

        int lineCount = Math.Max(leftLines.Length, rightLines.Length);
        for (int index = 0; index < lineCount; index++)
        {
            string leftLine = index < leftLines.Length ? leftLines[index] : "";
            string rightLine = index < rightLines.Length ? rightLines[index] : "";

            DrawMenuCardLine(leftLine, leftColor);
            Console.Write("  ");
            DrawMenuCardLine(rightLine, rightColor);
            Console.WriteLine();
        }

        ConsoleHelper.WriteColor(border, ConsoleColor.DarkCyan);
        Console.Write("  ");
        ConsoleHelper.WriteLineColor(border, ConsoleColor.DarkCyan);
        Console.WriteLine();
    }

    private static void DrawMenuCardLine(string text, ConsoleColor color)
    {
        int contentWidth = MenuCardWidth - 4;
        string fittedText = text.Length > contentWidth ? text[..contentWidth] : text.PadRight(contentWidth);

        ConsoleHelper.WriteColor("| ", ConsoleColor.DarkCyan);
        ConsoleHelper.WriteColor(fittedText, color);
        ConsoleHelper.WriteColor(" |", ConsoleColor.DarkCyan);
    }
}
