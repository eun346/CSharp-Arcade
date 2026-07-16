namespace ConsoleGameCollection.Models;

public class Deck
{
    private static readonly Random Random = new Random();

    private static readonly string[] Suits = { "Hearts", "Diamonds", "Clubs", "Spades" };

    private static readonly string[] Ranks =
    {
        "Ace",
        "2",
        "3",
        "4",
        "5",
        "6",
        "7",
        "8",
        "9",
        "10",
        "Jack",
        "Queen",
        "King"
    };

    private readonly List<Card> cards = new List<Card>();

    public Deck()
    {
        BuildDeck();
        Shuffle();
    }

    public Card DrawCard()
    {
        if (cards.Count == 0)
        {
            BuildDeck();
            Shuffle();
        }

        Card topCard = cards[0];
        cards.RemoveAt(0);
        return topCard;
    }

    private void BuildDeck()
    {
        cards.Clear();

        foreach (string suit in Suits)
        {
            foreach (string rank in Ranks)
            {
                cards.Add(new Card(suit, rank, GetCardValue(rank)));
            }
        }
    }

    private static int GetCardValue(string rank)
    {
        return rank switch
        {
            "Ace" => 11,
            "Jack" or "Queen" or "King" => 10,
            _ => int.Parse(rank)
        };
    }

    private void Shuffle()
    {
        // Fisher-Yates shuffle: walk backward and swap each card with a random earlier card.
        for (int index = cards.Count - 1; index > 0; index--)
        {
            int randomIndex = Random.Next(index + 1);
            (cards[index], cards[randomIndex]) = (cards[randomIndex], cards[index]);
        }
    }
}
