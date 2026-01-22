using System.Collections.Generic;

public class GameState
{
    public UnoDeck Deck { get; set; }
    public UnoCard CurrentStackCard { get; set; }
    public List<Player> Players { get; set; }
    public int CurrentTurnIndex { get; set; } = 0; // 0 for Player 1, 1 for Player 2
    public bool IsClockwise { get; set; } = true;

    public GameState()
    {
        Deck = new UnoDeck();
        Deck.Shuffle();
        CurrentStackCard = Deck.DrawCard();
    }

    public Player GetCurrentPlayer() => Players[CurrentTurnIndex];

    public void NextTurn()
    {
        // Simple logic to toggle between players
        CurrentTurnIndex = (CurrentTurnIndex + 1) % Players.Count;
    }
}