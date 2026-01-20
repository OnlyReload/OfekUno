using System.Collections.Generic;
using System.Data;

public class Player
{
    public Player(string name)
    {
        this.name = name;
        this.playerCards = new List<UnoCard>();
    }

    public string name { get; set; }
    public List<UnoCard> playerCards { get; set; }

    public int cardCount() {  return playerCards.Count; }





}