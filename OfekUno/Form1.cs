using System;
using System.IO;
using System.Windows.Forms;
using System.Xml.Linq;

namespace OfekUno
{
    public partial class Form1 : Form
    {
        public static int MyPlayerId; // Stores 0 or 1 based on what Server says

        public Form1()
        {
            InitializeComponent();
        }

        // Rename your Join Button to "Connect"
        private void player1_Click(object sender, EventArgs e)
        {
            string ip = "127.0.0.1"; // Or use a TextBox for IP
            //string name = txtName.Text; // Assuming you have a name box
            string name = "player";

            try
            {
                // 1. Connect
                ClientSocket.Connect(ip);

                // 2. Wait for Server to assign ID (WELCOME message)
                string response = ClientSocket.Reader.ReadLine();

                if (response.StartsWith("WELCOME"))
                {
                    // Format: WELCOME | 0
                    string[] parts = response.Split('|');
                    MyPlayerId = int.Parse(parts[1]);

                    // 3. Start Game
                    Player p = new Player(name);
                    Game gameForm = new Game(p);
                    gameForm.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not connect: " + ex.Message);
            }
        }
    }
}