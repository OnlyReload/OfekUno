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
        private GameState state;
        private int myPlayerIndex;

        // Update constructor to take the shared deck and the starting card
        public Game(Player player, GameState sharedState, int playerIndex)
        {
            InitializeComponent();
            this.player = player;
            this.state = sharedState;
            this.myPlayerIndex = playerIndex;

            SlideWelcome();

            // Use the shared deck for drawing player cards
            for (int i = 0; i < 5; i++)
            {
                UnoCard card = state.Deck.DrawCard(); // Drawing from the same deck object
                player.playerCards.Add(card);
                VisualUnoCard visualUnoCard = new VisualUnoCard(card);
                visualUnoCard.Margin = new Padding(0, 0, -30, 0);
                playerCardsPanel.Controls.Add(visualUnoCard);
            }

            // Use the specific card passed in as the stack
            VisualUnoCard vsstack = new VisualUnoCard(state.Deck.DrawCard());
            vsstack.Location = new Point(150, 150);
            this.Controls.Add(vsstack);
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