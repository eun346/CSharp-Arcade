using ConsoleGameCollection.Helpers;
using ConsoleGameCollection.Models;

namespace ConsoleGameCollection.Games;

public class BlackjackGame
{
    private const int CardHeight = 7;
    private const int CardsPerRow = 5;

    public void Play()
    {
        Deck deck = new Deck();
        List<Card> playerHand = new List<Card>();
        List<Card> dealerHand = new List<Card>();

        playerHand.Add(deck.DrawCard());
        dealerHand.Add(deck.DrawCard());
        playerHand.Add(deck.DrawCard());
        dealerHand.Add(deck.DrawCard());

        bool playerBlackjack = IsBlackjack(playerHand);
        bool dealerBlackjack = IsBlackjack(dealerHand);

        if (playerBlackjack || dealerBlackjack)
        {
            ConsoleHelper.ClearScreen();
            ConsoleHelper.WriteTitle("Blackjack");
            DrawTable(playerHand, dealerHand, hideDealerCard: false);
            DisplayFinalResult(playerHand, dealerHand);
            ConsoleHelper.Pause();
            return;
        }

        bool playerStanding = false;

        while (!playerStanding)
        {
            ConsoleHelper.ClearScreen();
            ConsoleHelper.WriteTitle("Blackjack");
            DrawTable(playerHand, dealerHand, hideDealerCard: true);

            if (CalculateHandValue(playerHand) > 21)
            {
                playerStanding = true;
                break;
            }

            ConsoleHelper.WritePanel(
                "Move",
                new[]
                {
                    "[1] HIT    Draw one more card",
                    "[2] STAND  Hold your total"
                },
                ConsoleColor.DarkGreen,
                ConsoleColor.Green);
            Console.WriteLine();

            string choice = ConsoleHelper.ReadChoice("Choose your move: ", new[] { "1", "2" });

            if (choice == "1")
            {
                playerHand.Add(deck.DrawCard());
            }
            else
            {
                playerStanding = true;
            }
        }

        if (CalculateHandValue(playerHand) <= 21)
        {
            while (CalculateHandValue(dealerHand) < 17)
            {
                dealerHand.Add(deck.DrawCard());
            }
        }

        ConsoleHelper.ClearScreen();
        ConsoleHelper.WriteTitle("Blackjack");
        DrawTable(playerHand, dealerHand, hideDealerCard: false);
        DisplayFinalResult(playerHand, dealerHand);
        ConsoleHelper.Pause();
    }

    private static void DrawTable(List<Card> playerHand, List<Card> dealerHand, bool hideDealerCard)
    {
        ConsoleHelper.WriteCentered("B L A C K J A C K   T A B L E", ConsoleColor.Green);
        Console.WriteLine();
        ConsoleHelper.WriteLineColor("        .----------------------------------------------------------.", ConsoleColor.DarkGreen);
        ConsoleHelper.WriteLineColor("        |                 DEALER                                  |", ConsoleColor.DarkGreen);
        ConsoleHelper.WriteLineColor("        '----------------------------------------------------------'", ConsoleColor.DarkGreen);

        DrawCards(dealerHand, hideDealerCard);
        Console.WriteLine();
        ConsoleHelper.WriteLineColor(
            hideDealerCard ? "Dealer total: hidden" : $"Dealer total: {CalculateHandValue(dealerHand)}",
            ConsoleColor.Yellow);

        Console.WriteLine();
        ConsoleHelper.WriteLineColor("        .----------------------------------------------------------.", ConsoleColor.DarkGreen);
        ConsoleHelper.WriteLineColor("        |                 PLAYER                                  |", ConsoleColor.DarkGreen);
        ConsoleHelper.WriteLineColor("        '----------------------------------------------------------'", ConsoleColor.DarkGreen);

        DrawCards(playerHand, hideFirstCard: false);

        Console.WriteLine();
        ConsoleHelper.WriteLineColor($"Your total: {CalculateHandValue(playerHand)}", ConsoleColor.Cyan);
        Console.WriteLine();
    }

    private static int CalculateHandValue(List<Card> hand)
    {
        int total = 0;
        int aceCount = 0;

        foreach (Card card in hand)
        {
            total += card.Value;

            if (card.Rank == "Ace")
            {
                aceCount++;
            }
        }

        // Aces start as 11, then step down to 1 only when the hand would bust.
        while (total > 21 && aceCount > 0)
        {
            total -= 10;
            aceCount--;
        }

        return total;
    }

    private static bool IsBlackjack(List<Card> hand)
    {
        return hand.Count == 2 && CalculateHandValue(hand) == 21;
    }

    private static void DisplayFinalResult(List<Card> playerHand, List<Card> dealerHand)
    {
        int playerTotal = CalculateHandValue(playerHand);
        int dealerTotal = CalculateHandValue(dealerHand);

        bool playerBlackjack = IsBlackjack(playerHand);
        bool dealerBlackjack = IsBlackjack(dealerHand);

        if (playerBlackjack && dealerBlackjack)
        {
            ConsoleHelper.WriteLineColor("Both you and the dealer have blackjack. It is a tie!", ConsoleColor.Yellow);
        }
        else if (playerBlackjack)
        {
            ConsoleHelper.WriteLineColor("Blackjack! You win!", ConsoleColor.Green);
        }
        else if (dealerBlackjack)
        {
            ConsoleHelper.WriteLineColor("The dealer has blackjack. Dealer wins.", ConsoleColor.Red);
        }
        else if (playerTotal > 21)
        {
            ConsoleHelper.WriteLineColor("You busted. Dealer wins.", ConsoleColor.Red);
        }
        else if (dealerTotal > 21)
        {
            ConsoleHelper.WriteLineColor("The dealer busted. You win!", ConsoleColor.Green);
        }
        else if (playerTotal > dealerTotal)
        {
            ConsoleHelper.WriteLineColor("You win!", ConsoleColor.Green);
        }
        else if (playerTotal < dealerTotal)
        {
            ConsoleHelper.WriteLineColor("Dealer wins.", ConsoleColor.Red);
        }
        else
        {
            ConsoleHelper.WriteLineColor("It is a tie.", ConsoleColor.Yellow);
        }
    }

    private static void DrawCards(List<Card> hand, bool hideFirstCard)
    {
        // Wrap cards so a long hand does not spill past a normal console window.
        for (int startIndex = 0; startIndex < hand.Count; startIndex += CardsPerRow)
        {
            int cardsInRow = Math.Min(CardsPerRow, hand.Count - startIndex);

            for (int line = 0; line < CardHeight; line++)
            {
                Console.Write("  ");

                for (int cardOffset = 0; cardOffset < cardsInRow; cardOffset++)
                {
                    int cardIndex = startIndex + cardOffset;
                    bool hidden = hideFirstCard && cardIndex == 0;
                    Card card = hand[cardIndex];
                    string[] cardLines = BuildCardArt(card, hidden);
                    ConsoleColor cardColor = hidden ? ConsoleColor.DarkCyan : GetCardColor(card);

                    ConsoleHelper.WriteColor(cardLines[line], cardColor);
                    Console.Write(" ");
                }

                Console.WriteLine();
            }
        }
    }

    private static string[] BuildCardArt(Card card, bool hidden)
    {
        if (hidden)
        {
            return new[]
            {
                ".--------.",
                "|########|",
                "|## ?? ##|",
                "|########|",
                "|## ?? ##|",
                "|########|",
                "'--------'"
            };
        }

        string rank = GetRankSymbol(card).PadRight(2);
        string rankRight = GetRankSymbol(card).PadLeft(2);
        string suit = GetSuitSymbol(card);

        return new[]
        {
            ".--------.",
            $"|{rank}      |",
            "|        |",
            $"|   {suit}    |",
            "|        |",
            $"|      {rankRight}|",
            "'--------'"
        };
    }

    private static string GetRankSymbol(Card card)
    {
        return card.Rank switch
        {
            "Ace" => "A",
            "Jack" => "J",
            "Queen" => "Q",
            "King" => "K",
            _ => card.Rank
        };
    }

    private static string GetSuitSymbol(Card card)
    {
        return card.Suit switch
        {
            "Hearts" => "H",
            "Diamonds" => "D",
            "Clubs" => "C",
            _ => "S"
        };
    }

    private static ConsoleColor GetCardColor(Card card)
    {
        if (card.Suit == "Hearts" || card.Suit == "Diamonds")
        {
            return ConsoleColor.Red;
        }

        return ConsoleColor.Gray;
    }
}
