using System;
using System.Collections.Generic;
using System.Linq;

public class UnoDeck
{
    private List<UnoCard> cards = new List<UnoCard>();
    private Random rng = new Random();

    public UnoDeck()
    {
        string[] colors = { "Red", "Blue", "Yellow", "Green" };
        string[] values = { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "Skip", "DrawTwo" };

        foreach (var color in colors)
        {
            foreach (var value in values)
            {
                cards.Add(new UnoCard(color, value));
                // Uno usually has two of each card (except 0), 
                // but let's keep it simple with one of each for now.
            }
        }

        // Add Wilds
        for (int i = 0; i < 4; i++)
        {
            cards.Add(new UnoCard("Wild", "Wild"));
        }
    }

    public void Shuffle()
    {
        cards = cards.OrderBy(x => rng.Next()).ToList();
    }

    public UnoCard DrawCard()
    {
        if (cards.Count == 0) return null; // Should handle reshuffling later
        UnoCard card = cards[0];
        cards.RemoveAt(0);
        return card;
    }

    public void PrintDeck()
    {
        foreach(var card in cards)
        {
            Console.WriteLine(card);
        }
    }

    public string stringDeck()
    {
        string final = "";
        foreach (var card in cards)
        {
            final +=card + " ";
        }
        return final;
    }
}