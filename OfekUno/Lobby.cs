using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace OfekUno
{
    public partial class Lobby : Form
    {
        private Player player;
        private bool isListening = true;

        private Label lblPlayerCount;
        private Button btnFindMatch;
        private ComboBox comboTheme;
        private RichTextBox txtRules;

        public Lobby(Player player)
        {
            InitializeComponent();
            this.player = player;
            SetupUI();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            Thread listeningThread = new Thread(ListenToServer) { IsBackground = true };
            listeningThread.Start();
        }

        private void SetupUI()
        {
            bool dark = Settings.IsDarkMode;
            this.Text = "Ofek UNO | Main Menu";
            this.Size = new Size(700, 500);
            this.BackColor = dark ? Color.FromArgb(18, 18, 18) : Color.WhiteSmoke;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            // Clear controls if we are refreshing for a theme change
            this.Controls.Clear();

            Label title = new Label
            {
                Text = $"WELCOME, {player.Name.ToUpper()}",
                Font = new Font("Segoe UI Black", 22, FontStyle.Bold),
                ForeColor = dark ? Color.White : Color.Black,
                Dock = DockStyle.Top,
                Height = 70,
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(title);

            // Left Side: Settings
            Label lblTheme = new Label { Text = "THEME:", ForeColor = Color.Gray, Location = new Point(30, 90), AutoSize = true };
            this.Controls.Add(lblTheme);

            comboTheme = new ComboBox { Location = new Point(30, 115), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            comboTheme.Items.AddRange(new string[] { "Dark Mode", "Light Mode" });
            comboTheme.SelectedIndex = dark ? 0 : 1;
            comboTheme.SelectedIndexChanged += (s, e) => {
                Settings.IsDarkMode = (comboTheme.SelectedIndex == 0);
                SetupUI();
            };
            this.Controls.Add(comboTheme);

            lblPlayerCount = new Label { Text = "PLAYERS ONLINE: 1/2", ForeColor = Color.LimeGreen, Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(30, 160), AutoSize = true };
            this.Controls.Add(lblPlayerCount);

            // Right Side: Rules Box
            Label lblRulesTitle = new Label { Text = "GAME RULES:", ForeColor = Color.Gray, Location = new Point(250, 90), AutoSize = true };
            this.Controls.Add(lblRulesTitle);

            txtRules = new RichTextBox
            {
                Location = new Point(250, 115),
                Size = new Size(400, 200),
                ReadOnly = true,
                BackColor = dark ? Color.FromArgb(30, 30, 30) : Color.White,
                ForeColor = dark ? Color.LightGray : Color.Black,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 10),
                Text = "• Match the color or number of the center card.\n" +
                       "• Wild cards allow you to choose the next color.\n" +
                       "• Skip: Opponent misses their turn.\n" +
                       "• Draw Two: Opponent draws 2 and is skipped.\n" +
                       "• You must click DRAW if you have no moves.\n" +
                       "• First to 0 cards wins the match!"
            };
            this.Controls.Add(txtRules);

            btnFindMatch = new Button
            {
                Text = "START GAME",
                Size = new Size(300, 60),
                Location = new Point(200, 360),
                BackColor = Color.DodgerBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnFindMatch.Click += (s, e) => {
                btnFindMatch.Enabled = false;
                btnFindMatch.Text = "WAITING FOR OPPONENT...";
                ClientSocket.Send("READY");
            };
            this.Controls.Add(btnFindMatch);

            /*
            Button btnLeaderboard = new Button
            {
                Text = "🏆 LEADERBOARD",
                Size = new Size(300, 45),
                Location = new Point(200, 430), // Placed below the Start Game button
                BackColor = Color.Gold,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLeaderboard.Click += (s, e) => ClientSocket.Send("GET_LEADERBOARD");

            this.Controls.Add(btnLeaderboard);
            */
        }

        private void ListenToServer()
        {
            try
            {
                while (isListening && ClientSocket.Reader != null)
                {
                    string msg = ClientSocket.Reader.ReadLine();
                    if (string.IsNullOrEmpty(msg)) break;

                    this.Invoke((MethodInvoker)delegate
                    {
                        if (msg.StartsWith("LOBBY_COUNT"))
                        {
                            lblPlayerCount.Text = $"PLAYERS ONLINE: {msg.Split('|')[1]}/2";
                        }
                        else if (msg == "MATCH_FOUND")
                        {
                            isListening = false;
                            new Game(player).Show();
                            this.Hide();
                        }
                        /*else if (msg.StartsWith("LEADERBOARD"))
                        {
                            string boardData = msg.Substring(12); // Strips the "LEADERBOARD|" part
                            MessageBox.Show(boardData, "Top 5 Global Players", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        } */
                    });
                }
            }
            catch { }
        }
    }
}