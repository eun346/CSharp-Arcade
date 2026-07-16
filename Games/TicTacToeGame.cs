using ConsoleGameCollection.Helpers;

namespace ConsoleGameCollection.Games;

public class TicTacToeGame
{
    // Every cell drawing must fit this size or the board borders will drift.
    private const int CellWidth = 7;
    private const int CellHeight = 5;
    private const string BoardIndent = "                       ";

    private static readonly int[,] WinningLines =
    {
        { 0, 1, 2 },
        { 3, 4, 5 },
        { 6, 7, 8 },
        { 0, 3, 6 },
        { 1, 4, 7 },
        { 2, 5, 8 },
        { 0, 4, 8 },
        { 2, 4, 6 }
    };

    public void Play()
    {
        char[] board = { '1', '2', '3', '4', '5', '6', '7', '8', '9' };
        char currentMark = 'X';

        while (true)
        {
            ShowBoardScreen(board);

            int playerNumber = currentMark == 'X' ? 1 : 2;
            Console.WriteLine($"Player {playerNumber} ({currentMark}), choose a position from 1 to 9.");

            int position = ReadBoardPosition(board);
            board[position - 1] = currentMark;

            if (HasPlayerWon(board, currentMark))
            {
                ShowBoardScreen(board);
                Console.WriteLine($"Player {playerNumber} ({currentMark}) wins!");
                break;
            }

            if (IsDraw(board))
            {
                ShowBoardScreen(board);
                Console.WriteLine("The game is a draw!");
                break;
            }

            currentMark = currentMark == 'X' ? 'O' : 'X';
        }

        ConsoleHelper.Pause();
    }

    private static void ShowBoardScreen(char[] board)
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.WriteTitle("Tic-Tac-Toe");
        DrawBoard(board);
    }

    private static int ReadBoardPosition(char[] board)
    {
        while (true)
        {
            Console.Write("Position: ");
            string input = (Console.ReadLine() ?? "").Trim();

            if (!int.TryParse(input, out int position))
            {
                ConsoleHelper.WriteError("Please enter a whole number from 1 to 9.");
                continue;
            }

            if (position < 1 || position > 9)
            {
                ConsoleHelper.WriteError("That position is outside the board. Choose 1 through 9.");
                continue;
            }

            if (board[position - 1] == 'X' || board[position - 1] == 'O')
            {
                ConsoleHelper.WriteError("That position is already taken. Choose another one.");
                continue;
            }

            return position;
        }
    }

    private static void DrawBoard(char[] board)
    {
        ConsoleHelper.WriteCentered("N E O N   G R I D", ConsoleColor.Cyan);
        ConsoleHelper.WriteCentered("Pick an open square number to claim it.", ConsoleColor.DarkGray);
        Console.WriteLine();

        for (int boardRow = 0; boardRow < 3; boardRow++)
        {
            WriteBoardBorder();

            for (int cellLine = 0; cellLine < CellHeight; cellLine++)
            {
                ConsoleHelper.WriteColor($"{BoardIndent}|", ConsoleColor.DarkCyan);

                for (int boardColumn = 0; boardColumn < 3; boardColumn++)
                {
                    int boardIndex = boardRow * 3 + boardColumn;
                    char mark = board[boardIndex];
                    string[] cellArt = GetCellArt(mark);
                    ConsoleColor cellColor = GetCellColor(mark);

                    ConsoleHelper.WriteColor(cellArt[cellLine], cellColor);
                    ConsoleHelper.WriteColor("|", ConsoleColor.DarkCyan);
                }

                Console.WriteLine();
            }
        }

        WriteBoardBorder();
        Console.WriteLine();
    }

    private static void WriteBoardBorder()
    {
        ConsoleHelper.WriteColor($"{BoardIndent}+", ConsoleColor.DarkCyan);

        for (int column = 0; column < 3; column++)
        {
            ConsoleHelper.WriteColor(new string('-', CellWidth), ConsoleColor.DarkCyan);
            ConsoleHelper.WriteColor("+", ConsoleColor.DarkCyan);
        }

        Console.WriteLine();
    }

    private static string[] GetCellArt(char mark)
    {
        if (mark == 'X')
        {
            return new[]
            {
                "X     X",
                " X   X ",
                "   X   ",
                " X   X ",
                "X     X"
            };
        }

        if (mark == 'O')
        {
            return new[]
            {
                " OOOOO ",
                "O     O",
                "O     O",
                "O     O",
                " OOOOO "
            };
        }

        return new[]
        {
            "       ",
            " .---. ",
            $" | {mark} | ",
            " '---' ",
            "       "
        };
    }

    private static ConsoleColor GetCellColor(char mark)
    {
        if (mark == 'X')
        {
            return ConsoleColor.Red;
        }

        if (mark == 'O')
        {
            return ConsoleColor.Green;
        }

        return ConsoleColor.DarkGray;
    }

    private static bool HasPlayerWon(char[] board, char mark)
    {
        for (int line = 0; line < WinningLines.GetLength(0); line++)
        {
            int first = WinningLines[line, 0];
            int second = WinningLines[line, 1];
            int third = WinningLines[line, 2];

            if (board[first] == mark && board[second] == mark && board[third] == mark)
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsDraw(char[] board)
    {
        foreach (char space in board)
        {
            if (space != 'X' && space != 'O')
            {
                return false;
            }
        }

        return true;
    }
}
