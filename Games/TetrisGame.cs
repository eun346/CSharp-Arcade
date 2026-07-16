using ConsoleGameCollection.Helpers;

namespace ConsoleGameCollection.Games;

public class TetrisGame
{
    private const int BoardWidth = 10;
    private const int BoardHeight = 20;
    private static readonly TimeSpan DropInterval = TimeSpan.FromMilliseconds(550);

    private readonly Random rng = new Random();

    private static readonly Dictionary<string, string[][]> ShapeRotations = new Dictionary<string, string[][]>
    {
        ["I"] = new string[][]
        {
            new[] { "....", "IIII", "....", "...." },
            new[] { "..I.", "..I.", "..I.", "..I." }
        },
        ["O"] = new string[][]
        {
            new[] { ".OO.", ".OO.", "....", "...." }
        },
        ["T"] = new string[][]
        {
            new[] { ".T..", "TTT.", "....", "...." },
            new[] { ".T..", ".TT.", ".T..", "...." },
            new[] { "....", "TTT.", ".T..", "...." },
            new[] { ".T..", "TT..", ".T..", "...." }
        },
        ["S"] = new string[][]
        {
            new[] { ".SS.", "SS..", "....", "...." },
            new[] { "S...", "SS..", ".S..", "...." }
        },
        ["Z"] = new string[][]
        {
            new[] { "ZZ..", ".ZZ.", "....", "...." },
            new[] { ".Z..", "ZZ..", "Z...", "...." }
        },
        ["J"] = new string[][]
        {
            new[] { "J...", "JJJ.", "....", "...." },
            new[] { ".JJ.", ".J..", ".J..", "...." },
            new[] { "....", "JJJ.", "..J.", "...." },
            new[] { ".J..", ".J..", "JJ..", "...." }
        },
        ["L"] = new string[][]
        {
            new[] { "..L.", "LLL.", "....", "...." },
            new[] { ".L..", ".L..", ".LL.", "...." },
            new[] { "....", "LLL.", "L...", "...." },
            new[] { "LL..", ".L..", ".L..", "...." }
        }
    };

    public void Play()
    {
        RenderStartScreen();
        ConsoleHelper.Pause("Press Enter to start Tetris...");

        char[,] board = CreateEmptyBoard();
        Piece activePiece = CreateRandomPiece();
        int score = 0;
        int linesCleared = 0;
        bool gameOver = !CanMove(board, activePiece, 0, 0, activePiece.RotationIndex);
        bool playerQuit = false;
        DateTime lastDrop = DateTime.UtcNow;

        ConsoleHelper.ClearScreen();
        ConsoleHelper.SetCursorVisible(false);

        try
        {
            Render(board, activePiece, score, linesCleared);

            while (!gameOver)
            {
                bool needsRender = false;

                // Drain all queued keys first so movement feels responsive between drops.
                while (!gameOver && Console.KeyAvailable)
                {
                    ConsoleKey key = Console.ReadKey(true).Key;

                    if (key == ConsoleKey.LeftArrow)
                    {
                        needsRender = TryMove(board, activePiece, 0, -1) || needsRender;
                    }
                    else if (key == ConsoleKey.RightArrow)
                    {
                        needsRender = TryMove(board, activePiece, 0, 1) || needsRender;
                    }
                    else if (key == ConsoleKey.UpArrow)
                    {
                        needsRender = TryRotate(board, activePiece) || needsRender;
                    }
                    else if (key == ConsoleKey.DownArrow)
                    {
                        if (TryMove(board, activePiece, 1, 0))
                        {
                            score++;
                        }
                        else
                        {
                            activePiece = LockPieceAndSpawnNext(board, activePiece, ref score, ref linesCleared, out gameOver);
                        }

                        lastDrop = DateTime.UtcNow;
                        needsRender = true;
                    }
                    else if (key == ConsoleKey.Spacebar)
                    {
                        int droppedRows = HardDrop(board, activePiece);
                        score += droppedRows * 2;
                        activePiece = LockPieceAndSpawnNext(board, activePiece, ref score, ref linesCleared, out gameOver);
                        lastDrop = DateTime.UtcNow;
                        needsRender = true;
                    }
                    else if (key == ConsoleKey.Q)
                    {
                        playerQuit = true;
                        gameOver = true;
                        needsRender = true;
                    }
                }

                if (!gameOver && DateTime.UtcNow - lastDrop >= DropInterval)
                {
                    if (!TryMove(board, activePiece, 1, 0))
                    {
                        activePiece = LockPieceAndSpawnNext(board, activePiece, ref score, ref linesCleared, out gameOver);
                    }

                    lastDrop = DateTime.UtcNow;
                    needsRender = true;
                }

                if (needsRender)
                {
                    Render(board, activePiece, score, linesCleared);
                }

                Thread.Sleep(20);
            }

            Render(board, activePiece, score, linesCleared);
        }
        finally
        {
            ConsoleHelper.SetCursorVisible(true);
            Console.ResetColor();
        }

        Console.WriteLine();

        if (playerQuit)
        {
            Console.WriteLine("You quit the Tetris round.");
        }
        else
        {
            Console.WriteLine("Game over! A new piece could not fit on the board.");
        }

        Console.WriteLine($"Final score: {score}");
        Console.WriteLine($"Lines cleared: {linesCleared}");
        ConsoleHelper.Pause();
    }

    private static char[,] CreateEmptyBoard()
    {
        char[,] board = new char[BoardHeight, BoardWidth];

        for (int row = 0; row < BoardHeight; row++)
        {
            for (int column = 0; column < BoardWidth; column++)
            {
                board[row, column] = ' ';
            }
        }

        return board;
    }

    private Piece CreateRandomPiece()
    {
        string[] names = { "I", "O", "T", "S", "Z", "J", "L" };
        string name = names[rng.Next(names.Length)];

        return new Piece(name, ShapeRotations[name])
        {
            Row = 0,
            Column = BoardWidth / 2 - 2
        };
    }

    private static bool TryMove(char[,] board, Piece piece, int rowOffset, int columnOffset)
    {
        if (!CanMove(board, piece, rowOffset, columnOffset, piece.RotationIndex))
        {
            return false;
        }

        piece.Row += rowOffset;
        piece.Column += columnOffset;
        return true;
    }

    private static bool TryRotate(char[,] board, Piece piece)
    {
        int nextRotationIndex = (piece.RotationIndex + 1) % piece.Rotations.Length;

        if (CanMove(board, piece, 0, 0, nextRotationIndex))
        {
            piece.RotationIndex = nextRotationIndex;
            return true;
        }

        return false;
    }

    private static int HardDrop(char[,] board, Piece piece)
    {
        int droppedRows = 0;

        while (CanMove(board, piece, 1, 0, piece.RotationIndex))
        {
            piece.Row++;
            droppedRows++;
        }

        return droppedRows;
    }

    private Piece LockPieceAndSpawnNext(
        char[,] board,
        Piece piece,
        ref int score,
        ref int linesCleared,
        out bool gameOver)
    {
        LockPiece(board, piece);

        int linesClearedNow = ClearCompletedLines(board);
        if (linesClearedNow > 0)
        {
            linesCleared += linesClearedNow;
            score += GetLineClearScore(linesClearedNow);
        }

        Piece nextPiece = CreateRandomPiece();
        gameOver = !CanMove(board, nextPiece, 0, 0, nextPiece.RotationIndex);
        return nextPiece;
    }

    private static bool CanMove(char[,] board, Piece piece, int rowOffset, int columnOffset, int rotationIndex)
    {
        string[] shape = piece.Rotations[rotationIndex];

        // Check the piece against the board after applying the requested move.
        for (int row = 0; row < shape.Length; row++)
        {
            for (int column = 0; column < shape[row].Length; column++)
            {
                char block = shape[row][column];

                if (block == '.')
                {
                    continue;
                }

                int boardRow = piece.Row + row + rowOffset;
                int boardColumn = piece.Column + column + columnOffset;

                if (boardColumn < 0 || boardColumn >= BoardWidth)
                {
                    return false;
                }

                if (boardRow >= BoardHeight)
                {
                    return false;
                }

                if (boardRow >= 0 && board[boardRow, boardColumn] != ' ')
                {
                    return false;
                }
            }
        }

        return true;
    }

    private static void LockPiece(char[,] board, Piece piece)
    {
        string[] shape = piece.CurrentShape;

        for (int row = 0; row < shape.Length; row++)
        {
            for (int column = 0; column < shape[row].Length; column++)
            {
                if (shape[row][column] == '.')
                {
                    continue;
                }

                int boardRow = piece.Row + row;
                int boardColumn = piece.Column + column;

                if (boardRow >= 0 && boardRow < BoardHeight && boardColumn >= 0 && boardColumn < BoardWidth)
                {
                    board[boardRow, boardColumn] = piece.Symbol;
                }
            }
        }
    }

    private static int ClearCompletedLines(char[,] board)
    {
        int clearedLines = 0;

        // Walk upward so shifted rows can be checked again in the same pass.
        for (int row = BoardHeight - 1; row >= 0; row--)
        {
            bool rowIsFull = true;

            for (int column = 0; column < BoardWidth; column++)
            {
                if (board[row, column] == ' ')
                {
                    rowIsFull = false;
                    break;
                }
            }

            if (!rowIsFull)
            {
                continue;
            }

            clearedLines++;

            for (int moveRow = row; moveRow > 0; moveRow--)
            {
                for (int column = 0; column < BoardWidth; column++)
                {
                    board[moveRow, column] = board[moveRow - 1, column];
                }
            }

            for (int column = 0; column < BoardWidth; column++)
            {
                board[0, column] = ' ';
            }

            // Check the same row again because rows above moved downward.
            row++;
        }

        return clearedLines;
    }

    private static int GetLineClearScore(int linesCleared)
    {
        if (linesCleared == 1)
        {
            return 100;
        }

        if (linesCleared == 2)
        {
            return 300;
        }

        if (linesCleared == 3)
        {
            return 500;
        }

        if (linesCleared >= 4)
        {
            return 800;
        }

        return 0;
    }

    private static void Render(char[,] board, Piece piece, int score, int linesCleared)
    {
        ConsoleHelper.MoveCursorHome();

        string[] leftPanel =
        {
            $"SCORE : {score,6}",
            $"LINES : {linesCleared,6}",
            $"LEVEL : {GetLevel(linesCleared),6}",
            "",
            "NEXT DROP",
            "AUTO FALL",
            "ACTIVE PIECE",
            $"   {piece.Name}",
            "",
            "CLEAR ROWS",
            "FOR BIG SCORE"
        };

        string[] rightPanel =
        {
            "CONTROLS",
            "",
            "<-  MOVE LEFT",
            "->  MOVE RIGHT",
            "UP  ROTATE",
            "DN  SOFT DROP",
            "SP  HARD DROP",
            "Q   QUIT",
            "",
            "FILL A ROW",
            "TO ERASE IT"
        };

        ConsoleHelper.WriteLineColor("+============================================================================+", ConsoleColor.DarkGreen);
        ConsoleHelper.WriteCentered("T E T R I S   M A T R I X", ConsoleColor.Green);
        ConsoleHelper.WriteLineColor("+============================================================================+", ConsoleColor.DarkGreen);

        for (int row = 0; row < BoardHeight; row++)
        {
            string leftText = row < leftPanel.Length ? leftPanel[row] : "";
            string rightText = row < rightPanel.Length ? rightPanel[row] : "";

            ConsoleHelper.WriteColor(FitPanelText(leftText), row < 3 ? ConsoleColor.Cyan : ConsoleColor.DarkGreen);
            ConsoleHelper.WriteColor("  <!", ConsoleColor.Green);

            for (int column = 0; column < BoardWidth; column++)
            {
                char cell = GetVisibleCell(board, piece, row, column);

                if (cell == ' ')
                {
                    ConsoleHelper.WriteColor(". ", ConsoleColor.DarkGreen);
                }
                else
                {
                    WriteBlock(cell);
                }
            }

            ConsoleHelper.WriteColor("!>  ", ConsoleColor.Green);
            ConsoleHelper.WriteLineColor(rightText.PadRight(18), row == 0 ? ConsoleColor.Cyan : ConsoleColor.Green);
        }

        ConsoleHelper.WriteColor(new string(' ', 20), ConsoleColor.DarkGreen);
        ConsoleHelper.WriteLineColor("  <!" + new string('=', BoardWidth * 2) + "!>", ConsoleColor.Green);
        ConsoleHelper.WriteColor(new string(' ', 23), ConsoleColor.DarkGreen);
        ConsoleHelper.WriteLineColor(@"\/\/\/\/\/\/\/\/\/\/", ConsoleColor.DarkGreen);
        Console.WriteLine("".PadRight(78));
    }

    private static void RenderStartScreen()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.WriteTitle("Tetris");
        ConsoleHelper.WriteCentered("F A L L I N G   B L O C K   M A T R I X", ConsoleColor.Green);
        Console.WriteLine();
        ConsoleHelper.WriteLineColor("                         [][]      [][]", ConsoleColor.Cyan);
        ConsoleHelper.WriteLineColor("                   [][]  [][]    [][][]", ConsoleColor.Yellow);
        ConsoleHelper.WriteLineColor("                   [][][][]        []", ConsoleColor.Magenta);
        ConsoleHelper.WriteLineColor("                       [][]    [][][][]", ConsoleColor.Green);
        Console.WriteLine();
        ConsoleHelper.WritePanel(
            "Controls",
            new[]
            {
                "Left Arrow  : move left",
                "Right Arrow : move right",
                "Up Arrow    : rotate",
                "Down Arrow  : soft drop",
                "Spacebar    : hard drop",
                "Q           : quit the round"
            },
            ConsoleColor.DarkGreen,
            ConsoleColor.Green);
        Console.WriteLine();
    }

    private static void WriteBlock(char symbol)
    {
        ConsoleHelper.WriteColor("[]", GetBlockColor(symbol));
    }

    private static ConsoleColor GetBlockColor(char symbol)
    {
        return symbol switch
        {
            'I' => ConsoleColor.Cyan,
            'O' => ConsoleColor.Yellow,
            'T' => ConsoleColor.Magenta,
            'S' => ConsoleColor.Green,
            'Z' => ConsoleColor.Red,
            'J' => ConsoleColor.Blue,
            'L' => ConsoleColor.DarkYellow,
            _ => ConsoleColor.White
        };
    }

    private static int GetLevel(int linesCleared)
    {
        return linesCleared / 5 + 1;
    }

    private static string FitPanelText(string text)
    {
        const int width = 18;
        return text.Length > width ? text[..width] : text.PadRight(width);
    }

    private static char GetVisibleCell(char[,] board, Piece piece, int boardRow, int boardColumn)
    {
        string[] shape = piece.CurrentShape;

        // Draw the falling piece over the settled board without copying the board.
        for (int row = 0; row < shape.Length; row++)
        {
            for (int column = 0; column < shape[row].Length; column++)
            {
                if (shape[row][column] == '.')
                {
                    continue;
                }

                int activeRow = piece.Row + row;
                int activeColumn = piece.Column + column;

                if (activeRow == boardRow && activeColumn == boardColumn)
                {
                    return piece.Symbol;
                }
            }
        }

        return board[boardRow, boardColumn];
    }

    private class Piece
    {
        public string Name { get; }
        public string[][] Rotations { get; }
        public int RotationIndex { get; set; }
        public int Row { get; set; }
        public int Column { get; set; }
        public char Symbol => Name[0];
        public string[] CurrentShape => Rotations[RotationIndex];

        public Piece(string name, string[][] rotations)
        {
            Name = name;
            Rotations = rotations;
        }
    }
}
