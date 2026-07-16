using System.Text;
using ConsoleGameCollection.Helpers;

namespace ConsoleGameCollection.Games;

public class HangmanGame
{
    private const int MaximumWrongGuesses = 6;
    private static readonly Random Random = new Random();

    private static readonly string[] Words =
    {
        "computer",
        "variable",
        "method",
        "condition",
        "console",
        "keyboard",
        "program",
        "learning",
        "array",
        "string",
        "class",
        "object"
    };

    public void Play()
    {
        string word = Words[Random.Next(Words.Length)];
        List<char> guesses = new List<char>();
        int misses = 0;
        bool won = false;

        while (misses < MaximumWrongGuesses && !won)
        {
            ConsoleHelper.ClearScreen();
            DrawRound(word, guesses, misses);

            char guess = ReadLetterGuess(guesses);
            guesses.Add(guess);

            if (word.Contains(guess))
            {
                Console.WriteLine($"Good guess! The word contains '{guess}'.");
            }
            else
            {
                misses++;
                Console.WriteLine($"Sorry, the word does not contain '{guess}'.");
            }

            won = IsWordFullyGuessed(word, guesses);

            if (!won && misses < MaximumWrongGuesses)
            {
                ConsoleHelper.Pause();
            }
        }

        ConsoleHelper.ClearScreen();
        DrawRound(word, guesses, misses);

        if (won)
        {
            ConsoleHelper.WriteLineColor("You won! You guessed the word.", ConsoleColor.Green);
        }
        else
        {
            ConsoleHelper.WriteLineColor("You lost. The hangman is complete.", ConsoleColor.Red);
        }

        Console.WriteLine($"The word was: {word}");
        ConsoleHelper.Pause();
    }

    private static void DrawRound(string word, List<char> guesses, int misses)
    {
        ConsoleHelper.WriteTitle("Hangman");
        ConsoleHelper.WriteCentered("T H E   G A L L O W S", ConsoleColor.Green);
        Console.WriteLine();

        DrawGallows(misses);
        Console.WriteLine();

        ConsoleHelper.WritePanel(
            "Puzzle Board",
            new[]
            {
                $"Word    : {BuildHiddenWord(word, guesses)}",
                $"Misses  : [{ConsoleHelper.BuildProgressBar(misses, MaximumWrongGuesses, 18)}] {misses}/{MaximumWrongGuesses}",
                $"Letters : {BuildGuessedLettersText(guesses)}"
            },
            ConsoleColor.DarkGreen,
            ConsoleColor.Green);

        Console.WriteLine();
    }

    private static void DrawGallows(int misses)
    {
        // Each miss reveals one body part, which keeps the drawing logic easy to tweak.
        string head = misses >= 1 ? "O" : " ";
        string body = misses >= 2 ? "|" : " ";
        string leftArm = misses >= 3 ? "/" : " ";
        string rightArm = misses >= 4 ? "\\" : " ";
        string leftLeg = misses >= 5 ? "/" : " ";
        string rightLeg = misses >= 6 ? "\\" : " ";

        string[] gallows =
        {
            "                 __________________",
            "                |                  |",
            $"                |                  {head}",
            $"                |                 {leftArm}{body}{rightArm}",
            $"                |                 {leftLeg} {rightLeg}",
            "                |",
            "          ______|______",
            "         /_____________\\",
            "          ||         ||"
        };

        foreach (string line in gallows)
        {
            ConsoleHelper.WriteLineColor(line, ConsoleColor.Green);
        }
    }

    private static char ReadLetterGuess(List<char> guessedLetters)
    {
        while (true)
        {
            Console.Write("Guess one letter: ");
            string input = (Console.ReadLine() ?? "").Trim().ToLower();

            if (input.Length != 1 || !char.IsLetter(input[0]))
            {
                ConsoleHelper.WriteError("Please enter exactly one letter.");
                continue;
            }

            char guess = input[0];

            if (guessedLetters.Contains(guess))
            {
                ConsoleHelper.WriteError("You already guessed that letter. Try another one.");
                continue;
            }

            return guess;
        }
    }

    private static string BuildHiddenWord(string word, List<char> guessedLetters)
    {
        StringBuilder visibleWord = new StringBuilder();

        foreach (char letter in word)
        {
            if (guessedLetters.Contains(letter))
            {
                visibleWord.Append(letter);
            }
            else
            {
                visibleWord.Append('_');
            }

            visibleWord.Append(' ');
        }

        return visibleWord.ToString();
    }

    private static string BuildGuessedLettersText(List<char> guessedLetters)
    {
        if (guessedLetters.Count == 0)
        {
            return "none yet";
        }

        return string.Join(", ", guessedLetters);
    }

    private static bool IsWordFullyGuessed(string word, List<char> guessedLetters)
    {
        foreach (char letter in word)
        {
            if (!guessedLetters.Contains(letter))
            {
                return false;
            }
        }

        return true;
    }
}
