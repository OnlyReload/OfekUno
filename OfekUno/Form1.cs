using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
//friday
namespace OfekUno
{
    public partial class Form1 : Form
    {

        private GameState sharedState;
        private bool isPlayer1Joined = false;

        public Form1()
        {
            InitializeComponent();
            /*UnoDeck unoDeck1 = new UnoDeck();
            unoDeck1.PrintDeck();
            Console.WriteLine();
            unoDeck1.Shuffle();
            unoDeck1.PrintDeck();


            List<VisualUnoCard> player1cards = new List<VisualUnoCard>();

            for(int i = 0; i < 5; i++)
            {
                VisualUnoCard card = new VisualUnoCard(unoDeck1.DrawCard());
                player1cards.Add(card);
                Point location = new Point(i*120,20);
                card.Location = location;
                this.Controls.Add(card);
            }
            */


        }


        private void player1_Click(object sender, EventArgs e)
        {
            if (!isPlayer1Joined) {
                sharedState = new GameState();
                Player player1 = new Player(txtName.Text);
                Game gameWindow1 = new Game(player1, sharedState, 0); // Index 0
                gameWindow1.Show();

                isPlayer1Joined = true;
                gameWindow1.lblStatus.Text = "Player 1 Joined. Waiting for Player 2...";
                startBtn.Text = "Join as Player 2";
                txtName.Clear();
                this.Hide();

            }
            else
            {
                Player p2 = new Player(txtName.Text);
                Game gameWindow2 = new Game(p2, sharedState, 1); // Index 1
                gameWindow2.Show();
                this.Hide();
            }

        }

        private void player2_Click_1(object sender, EventArgs e)
        {
            Player player2 = new Player("player2");
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

        }
    }
}
