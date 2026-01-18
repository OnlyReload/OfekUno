using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OfekUno
{
    public partial class Game : Form
    {

        private Player player;
        public Game(Player player)
        {
            InitializeComponent();
            this.player = player;

            UnoDeck deck = new UnoDeck();

            for (int i = 0; i < 5; i++)
            {
                UnoCard card = deck.DrawCard();
                player.playerCards.Add(card);
                Point location = new Point(i * 120, 20);
                VisualUnoCard visualUnoCard = new VisualUnoCard(card);
                visualUnoCard.Location = location;
                this.Controls.Add(visualUnoCard);
            }








        }

        private void Game_Load(object sender, EventArgs e)
        {

        }
    }
}
