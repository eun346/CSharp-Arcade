namespace ConsoleGameCollection.Helpers;

public static class ConsoleHelper
{
    public const int FrameWidth = 78;

    public static void WriteTitle(string title)
    {
        WriteFrameEdge('=', ConsoleColor.DarkCyan);
        WriteFramedContent(title.ToUpperInvariant(), ConsoleColor.Cyan, centered: true);
        WriteFrameEdge('=', ConsoleColor.DarkCyan);
        Console.WriteLine();
    }

    public static void ClearScreen()
    {
        // Console.Clear can fail when the app is run with redirected output during tests.
        try
        {
            Console.Clear();
        }
        catch (IOException)
        {
            Console.WriteLine();
        }
    }

    public static void MoveCursorHome()
    {
        // Some hosts do not expose cursor positioning, so rendering should degrade gracefully.
        try
        {
            Console.SetCursorPosition(0, 0);
        }
        catch (IOException)
        {
            Console.WriteLine();
        }
    }

    public static void SetCursorVisible(bool visible)
    {
        try
        {
            Console.CursorVisible = visible;
        }
        catch (IOException)
        {
            // Cursor visibility is cosmetic; ignore it when the host does not support it.
        }
    }

    public static void WritePanel(
        string title,
        IEnumerable<string> lines,
        ConsoleColor borderColor = ConsoleColor.DarkCyan,
        ConsoleColor textColor = ConsoleColor.Gray)
    {
        WriteFrameEdge('=', borderColor);

        if (!string.IsNullOrWhiteSpace(title))
        {
            WriteFramedContent(title.ToUpperInvariant(), ConsoleColor.Cyan, centered: true);
            WriteFrameEdge('-', borderColor);
        }

        foreach (string line in lines)
        {
            WriteFramedContent(line, textColor);
        }

        WriteFrameEdge('=', borderColor);
    }

    public static void WriteFrameEdge(char fillCharacter, ConsoleColor color, int width = FrameWidth)
    {
        WriteColor("+", color);
        WriteColor(new string(fillCharacter, width - 2), color);
        WriteLineColor("+", color);
    }

    public static void WriteFramedContent(
        string text,
        ConsoleColor textColor = ConsoleColor.Gray,
        bool centered = false,
        int width = FrameWidth)
    {
        int contentWidth = width - 4;
        string fittedText = TrimAndPad(text, contentWidth, centered);

        WriteColor("| ", ConsoleColor.DarkCyan);
        WriteColor(fittedText, textColor);
        WriteLineColor(" |", ConsoleColor.DarkCyan);
    }

    public static void WriteCentered(string text, ConsoleColor color = ConsoleColor.Gray, int width = FrameWidth)
    {
        WriteLineColor(TrimAndPad(text, width, centered: true), color);
    }

    public static void WriteColor(string text, ConsoleColor color)
    {
        ConsoleColor previousColor = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.Write(text);
        Console.ForegroundColor = previousColor;
    }

    public static void WriteLineColor(string text, ConsoleColor color)
    {
        WriteColor(text, color);
        Console.WriteLine();
    }

    public static string BuildProgressBar(int filled, int maximum, int width)
    {
        if (maximum <= 0)
        {
            return new string('.', width);
        }

        int clampedFilled = Math.Clamp(filled, 0, maximum);
        int filledWidth = (int)Math.Round((double)clampedFilled / maximum * width);

        return new string('#', filledWidth) + new string('.', width - filledWidth);
    }

    public static string ReadChoice(string prompt, string[] validChoices)
    {
        while (true)
        {
            WriteColor(prompt, ConsoleColor.Cyan);
            string input = (Console.ReadLine() ?? "").Trim();

            if (validChoices.Contains(input))
            {
                return input;
            }

            WriteError($"Please enter one of these choices: {string.Join(", ", validChoices)}");
        }
    }

    public static bool AskYesNo(string prompt)
    {
        while (true)
        {
            WriteColor($"{prompt} (y/n): ", ConsoleColor.Cyan);
            string input = (Console.ReadLine() ?? "").Trim().ToLower();

            if (input == "y" || input == "yes")
            {
                return true;
            }

            if (input == "n" || input == "no")
            {
                return false;
            }

            WriteError("Please enter y or n.");
        }
    }

    public static void Pause(string message = "Press Enter to continue...")
    {
        Console.WriteLine();
        Console.Write(message);
        Console.ReadLine();
    }

    public static void WriteError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    private static string TrimAndPad(string text, int width, bool centered)
    {
        string fittedText = text.Length > width ? text[..width] : text;

        if (!centered)
        {
            return fittedText.PadRight(width);
        }

        int leftPadding = Math.Max(0, (width - fittedText.Length) / 2);
        return new string(' ', leftPadding) + fittedText.PadRight(width - leftPadding);
    }
}
