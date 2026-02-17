using System.Collections.Generic;

namespace OfekUno
{
    public class Player
    {
        public string Name { get; set; }

        // The Game.cs code looks for "Hand", so we name it Hand here
        public List<UnoCard> Hand { get; set; } = new List<UnoCard>();

        public Player(string name)
        {
            Name = name;
        }
    }
}