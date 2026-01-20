using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//second version
namespace OfekUno
{
    public partial class Game : Form
    {
        private Player player;

        public Game(Player player)
        {
            InitializeComponent();
            this.player = player;

            // Start the simple slide animation
            SlideWelcome();

            // Setup the Deck
            UnoDeck deck = new UnoDeck();
            deck.Shuffle();

            // Setup the Panel for cards
            playerCardsPanel.WrapContents = false;
            playerCardsPanel.AutoScroll = true;

            // Draw 5 cards and add them to the hand
            for (int i = 0; i < 5; i++)
            {
                UnoCard card = deck.DrawCard();
                player.playerCards.Add(card);

                VisualUnoCard visualUnoCard = new VisualUnoCard(card);

                // Keep the stacking margin
                visualUnoCard.Margin = new Padding(0, 0, -30, 0);

                playerCardsPanel.Controls.Add(visualUnoCard);
            }
        }

        private void Game_Load(object sender, EventArgs e)
        {
        }

        private async void SlideWelcome()
        {
            // Reset welcome text

            welcome.Font = new Font("Arial", 16, FontStyle.Bold);
            welcome.Text = $"Good luck, {player.name}!";

            Color[] partyColors = { Color.Red, Color.Orange, Color.Gold, Color.LimeGreen, Color.DeepSkyBlue, Color.MediumPurple };
            int colorIndex = 0;

            int targetY = welcome.Location.Y;
            // Start off-screen
            welcome.Location = new Point(welcome.Location.X, -50);

            // Slide down to the target position
            while (welcome.Location.Y < targetY)
            {
                welcome.Location = new Point(welcome.Location.X, welcome.Location.Y + 2);
                welcome.ForeColor = partyColors[colorIndex % partyColors.Length];
                colorIndex++;
                await Task.Delay(10);
            }
            for(int i = 0; i < partyColors.Length*5; i++)
            {
                welcome.ForeColor = partyColors[colorIndex % partyColors.Length];
                colorIndex++;
                await Task.Delay(30);
            }
            welcome.Hide();
        }
    }
}