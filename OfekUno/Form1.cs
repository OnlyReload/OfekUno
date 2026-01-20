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
    public partial class Form1 : Form
    {
        private Player player;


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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        public void picked(Button button) { 
            button.Enabled = false;
        
        }

        private void player1_Click(object sender, EventArgs e)
        {
            
            Player player = new Player("ofek");
            Game game = new Game(player);
            game.Show();
        }

        private void player2_Click_1(object sender, EventArgs e)
        {
            Player player = new Player("player2");
            Game game = new Game(player);
            game.Show();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

        }
    }
}
