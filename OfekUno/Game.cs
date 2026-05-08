using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace OfekUno
{
    public partial class Game : Form
    {
        private Player player;
        private bool isListening = true;
        private VisualUnoCard currentDiscardPile;
        private Panel topBar;
        private Button btnToggleChat;
        private Panel chatPanel;
        private RichTextBox txtChatHistory;
        private TextBox txtChatInput;
        public Game(Player player)
        {
            InitializeComponent();
            this.player = player;
            SetupModernUI();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            Application.DoEvents();
            Thread listeningThread = new Thread(ListenToServer);
            listeningThread.IsBackground = true;
            listeningThread.Start();
        }

        private void SetupModernUI()
        {
            this.Text = $"Ofek UNO | Playing as: {player.Name}";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // 2. Initialize the Top Bar (Must happen before styling it!)
            topBar = new Panel();
            topBar.Dock = DockStyle.Top;
            topBar.Height = 80;
            this.Controls.Add(topBar);

            // 3. APPLY THEME (This was likely above the 'new Panel()' line before)
            this.BackColor = Settings.IsDarkMode ? Color.FromArgb(18, 18, 18) : Color.WhiteSmoke;
            topBar.BackColor = Settings.IsDarkMode ? Color.FromArgb(25, 25, 25) : Color.LightGray;
            welcome.ForeColor = Settings.IsDarkMode ? Color.White : Color.Black;

            // 4. Setup Welcome Label inside Top Bar
            welcome.Parent = topBar;
            welcome.Dock = DockStyle.Fill;
            welcome.Font = new Font("Segoe UI Black", 22, FontStyle.Bold);
            welcome.TextAlign = ContentAlignment.MiddleCenter;
            welcome.Text = "WAITING FOR OPPONENT...";

            Button btnInstructions = new Button();
            btnInstructions.Text = "? RULES";
            btnInstructions.Size = new Size(100, 40);
            btnInstructions.Location = new Point(this.Width - 130, 20);
            btnInstructions.FlatStyle = FlatStyle.Flat;
            btnInstructions.ForeColor = Color.LightGray;
            btnInstructions.BackColor = Color.FromArgb(40, 40, 40);
            btnInstructions.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnInstructions.Cursor = Cursors.Hand;
            btnInstructions.FlatAppearance.BorderSize = 0;
            btnInstructions.Click += (s, e) => MessageBox.Show("1. Match Color or Number.\n2. Click DECK to draw.\n3. Wild cards change color.\n4. Skip/Draw Two affect opponent.\n5. Empty hand wins!", "Rules");
            topBar.Controls.Add(btnInstructions);
            btnInstructions.BringToFront();

            draw.Parent = this;
            draw.Size = new Size(120, 180);
            draw.Location = new Point(550, 200);
            draw.FlatStyle = FlatStyle.Flat;
            draw.BackColor = Color.FromArgb(200, 30, 30);
            draw.ForeColor = Color.White;
            draw.Font = new Font("Segoe UI Black", 16, FontStyle.Bold);
            draw.Text = "UNO\nDECK\n\nDraw";
            draw.FlatAppearance.BorderSize = 2;
            draw.FlatAppearance.BorderColor = Color.White;
            draw.Cursor = Cursors.Hand;
            draw.Visible = true;

            playerCardsPanel.Parent = this;
            playerCardsPanel.BackColor = Color.FromArgb(30, 30, 30);
            playerCardsPanel.Height = 220;
            playerCardsPanel.Dock = DockStyle.Bottom;
            playerCardsPanel.WrapContents = false;
            playerCardsPanel.AutoScroll = true;
            playerCardsPanel.Padding = new Padding(20, 20, 0, 0);

            // --- 5. THE POP-UP CHAT UI ---
            bool dark = Settings.IsDarkMode;

            // The Toggle Button (You can add your image to this later!)
            btnToggleChat = new Button
            {
                Text = "💬",
                Font = new Font("Segoe UI", 20),
                Size = new Size(60, 60),
                Location = new Point(this.Width - 90, this.Height - 300), // Floats above the hand
                BackColor = Color.DodgerBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnToggleChat.FlatAppearance.BorderSize = 0;
            btnToggleChat.Click += (s, e) =>
            {
                chatPanel.Visible = !chatPanel.Visible; // Toggle show/hide
                if (chatPanel.Visible)
                {
                    btnToggleChat.BackColor = Color.DodgerBlue; // Reset notification color
                    txtChatInput.Focus();
                }
            };
            this.Controls.Add(btnToggleChat);
            btnToggleChat.BringToFront();

            // The Chat Panel (Hidden by default)
            chatPanel = new Panel
            {
                Size = new Size(300, 350),
                Location = new Point(this.Width - 330, this.Height - 660), // Positions right above the button
                BackColor = dark ? Color.FromArgb(40, 40, 40) : Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false // Hidden until clicked
            };
            this.Controls.Add(chatPanel);
            chatPanel.BringToFront();

            // The Chat History Box
            txtChatHistory = new RichTextBox
            {
                Dock = DockStyle.Top,
                Height = 300,
                ReadOnly = true,
                BackColor = dark ? Color.FromArgb(30, 30, 30) : Color.WhiteSmoke,
                ForeColor = dark ? Color.White : Color.Black,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 10)
            };
            chatPanel.Controls.Add(txtChatHistory);

            // The Input Box
            txtChatInput = new TextBox
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                BackColor = dark ? Color.FromArgb(50, 50, 50) : Color.White,
                ForeColor = dark ? Color.White : Color.Black,
                Font = new Font("Segoe UI", 12),
                BorderStyle = BorderStyle.FixedSingle
            };
            // Send message when 'Enter' is pressed
            txtChatInput.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(txtChatInput.Text))
                {
                    ClientSocket.Send($"CHAT|{player.Name}|{txtChatInput.Text}");
                    txtChatInput.Clear();
                    e.SuppressKeyPress = true; // Stops the "ding" sound
                }
            };
            chatPanel.Controls.Add(txtChatInput);
        }

        private void ListenToServer()
        {
            try
            {
                while (isListening && ClientSocket.Reader != null)
                {
                    string message = ClientSocket.Reader.ReadLine();
                    if (string.IsNullOrEmpty(message))
                    {
                        // Gracefully handle opponent leaving
                        this.Invoke((MethodInvoker)delegate {
                            if (!this.IsDisposed)
                            {
                                MessageBox.Show("Opponent left or Server disconnected.", "Disconnected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                Application.Exit();
                            }
                        });
                        break;
                    }

                    this.Invoke((MethodInvoker)delegate
                    {
                        if (!this.IsDisposed) ProcessMessage(message);
                    });
                }
            }
            catch { }
        }

        private void ProcessMessage(string message)
        {
            string[] parts = message.Split('|');
            if (parts.Length == 0) return;
            string command = parts[0];

            switch (command)
            {
                case "MSG":
                    if (parts.Length > 1) welcome.Text = parts[1];
                    break;
                case "HAND":
                    if (parts.Length > 1) UpdateHand(parts[1]);
                    break;
                case "START":
                    UpdateTopCardVisual(parts[1]);
                    welcome.Text = "GAME STARTED!";
                    welcome.ForeColor = Color.White;
                    draw.Visible = true;
                    draw.Enabled = false;
                    draw.BringToFront();
                    break;
                case "ADD":
                    int pID = int.Parse(parts[1]);
                    if (Login.MyPlayerId == pID) AddNewCardToHand(parts[2]);
                    break;
                case "WON":
                    DeclareWinner(parts[1]);
                    break;
                case "TURN":
                    int turnIndex = int.Parse(parts[1]);
                    UpdateTopCardVisual(parts[2]);

                    if (Login.MyPlayerId == turnIndex)
                    {
                        welcome.Text = "YOUR TURN!";
                        welcome.ForeColor = Color.LimeGreen;
                        playerCardsPanel.Enabled = true;
                        draw.Enabled = true;
                        draw.BackColor = Color.FromArgb(200, 30, 30);
                    }
                    else
                    {
                        welcome.Text = "OPPONENT'S TURN...";
                        welcome.ForeColor = Color.Tomato;
                        playerCardsPanel.Enabled = false;
                        draw.Enabled = false;
                        draw.BackColor = Color.FromArgb(80, 20, 20);
                    }
                    draw.BringToFront();
                    break;

                case "CHAT":
                    string senderName = parts[1];
                    string chatMsg = parts[2];

                    // Add text and scroll to the bottom
                    txtChatHistory.AppendText($"[{senderName}]: {chatMsg}\n");
                    txtChatHistory.ScrollToCaret();

                    // If the chat is closed, make the button glow orange to notify the player!
                    if (!chatPanel.Visible)
                    {
                        btnToggleChat.BackColor = Color.Orange;
                    }
                    break;
            }
        }

        private void UpdateTopCardVisual(string cardText)
        {
            if (currentDiscardPile != null)
            {
                this.Controls.Remove(currentDiscardPile);
                currentDiscardPile.Dispose();
            }

            string[] cardParts = cardText.Split(' ');
            currentDiscardPile = new VisualUnoCard(new UnoCard(cardParts[0], cardParts[1]));
            currentDiscardPile.Location = new Point(this.Width / 2 - 180, 200);
            this.Controls.Add(currentDiscardPile);
            currentDiscardPile.BringToFront();
        }

        private void AddNewCardToHand(string cardText)
        {
            string[] parts = cardText.Split(' ');
            if (parts.Length < 2) return;
            UnoCard cardObj = new UnoCard(parts[0], parts[1]);
            player.Hand.Add(cardObj);

            VisualUnoCard visualCard = new VisualUnoCard(cardObj);
            visualCard.Margin = new Padding(0, 0, -30, 0);
            visualCard.Cursor = Cursors.Hand;
            visualCard.Click += VisualCard_Click;
            playerCardsPanel.Controls.Add(visualCard);
        }

        private void UpdateHand(string cardString)
        {
            playerCardsPanel.SuspendLayout();
            playerCardsPanel.Controls.Clear();
            player.Hand.Clear();

            string[] cardStrings = cardString.Split(',');
            foreach (string cStr in cardStrings)
            {
                if (!string.IsNullOrWhiteSpace(cStr))
                {
                    AddNewCardToHand(cStr.Trim());
                }
            }
            playerCardsPanel.ResumeLayout(true);
        }

        private void VisualCard_Click(object sender, EventArgs e)
        {
            VisualUnoCard clickedCard = sender as VisualUnoCard;
            UnoCard topCard = currentDiscardPile.CardData;
            UnoCard myCard = clickedCard.CardData;

            if (myCard.Color == "Wild")
            {
                using (ColorPicker picker = new ColorPicker())
                {
                    if (picker.ShowDialog() == DialogResult.OK)
                    {
                        string WildnColor = picker.SelectedColor;
                        playerCardsPanel.Controls.Remove(clickedCard);

                        if (playerCardsPanel.Controls.Count == 0)
                        {
                            ClientSocket.Send($"WIN|{player.Name}");
                            playerCardsPanel.Enabled = false;
                            draw.Enabled = false;
                            return;
                        }

                        playerCardsPanel.Enabled = false;
                        draw.Enabled = false;
                        ClientSocket.Send($"PLAY|{WildnColor} {myCard.Value}");
                        return;
                    }
                    return;
                }
            }

            if (myCard.Color == topCard.Color || myCard.Value == topCard.Value)
            {
                clickedCard.Enabled = false;
                playerCardsPanel.Controls.Remove(clickedCard);

                if (playerCardsPanel.Controls.Count == 0)
                {
                    ClientSocket.Send($"WIN|{player.Name}");
                    playerCardsPanel.Enabled = false;
                    draw.Enabled = false;
                    return;
                }

                ClientSocket.Send($"PLAY|{clickedCard.CardData}");
                playerCardsPanel.Enabled = false;
                draw.Enabled = false;
            }
            else
            {
                MessageBox.Show($"Invalid Move!\nYou must match the Color ({topCard.Color}) or Value ({topCard.Value}).", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void draw_Click(object sender, EventArgs e)
        {
            ClientSocket.Send("DRAW");
        }

        private System.Windows.Forms.Timer confettiTimer;
        private System.Windows.Forms.Timer stopTimer;
        private Random confettiRng = new Random();

        public void DeclareWinner(string winnerName)
        {
            // Removed isListening = false; so we can hear the server for Rematch!
            draw.Visible = false;
            playerCardsPanel.Enabled = false;

            welcome.Text = $"🏆 {winnerName.ToUpper()} HAS WON! 🏆";
            welcome.ForeColor = Color.Gold;

            confettiTimer = new System.Windows.Forms.Timer { Interval = 100 };
            confettiTimer.Tick += (s, e) =>
            {
                Panel p = new Panel();
                p.Width = confettiRng.Next(8, 15);
                p.Height = confettiRng.Next(8, 15);
                p.Location = new Point(confettiRng.Next(0, this.Width), -20);
                Color[] colors = { Color.Red, Color.DodgerBlue, Color.Yellow, Color.LimeGreen, Color.Purple, Color.HotPink, Color.Cyan };
                p.BackColor = colors[confettiRng.Next(colors.Length)];
                this.Controls.Add(p);
                p.BringToFront();

                System.Windows.Forms.Timer fallTimer = new System.Windows.Forms.Timer { Interval = 30 };
                fallTimer.Tick += (fs, fe) =>
                {
                    p.Top += 7;
                    if (p.Top > this.Height)
                    {
                        fallTimer.Stop();
                        this.Controls.Remove(p);
                        p.Dispose();
                        fallTimer.Dispose();
                    }
                };
                fallTimer.Start();
            };
            confettiTimer.Start();

            stopTimer = new System.Windows.Forms.Timer { Interval = 8000 };
            stopTimer.Tick += (s, e) =>
            {
                confettiTimer.Stop();
                stopTimer.Stop();
                confettiTimer.Dispose();
                stopTimer.Dispose();

                // Clear the confetti from the screen
                for (int i = this.Controls.Count - 1; i >= 0; i--)
                {
                    Control c = this.Controls[i];
                    if (c is Panel && c.Width <= 20)
                    {
                        this.Controls.Remove(c);
                        c.Dispose();
                    }
                }

                // Show the Play Again Dialog
                DialogResult result = MessageBox.Show("Do you want to play a Rematch?", "Game Over", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    ClientSocket.Send("REMATCH");
                    welcome.Text = "WAITING FOR OPPONENT TO ACCEPT...";
                    welcome.ForeColor = Color.White;

                    // Clear the board for the next round
                    playerCardsPanel.Controls.Clear();
                    player.Hand.Clear();
                    draw.Visible = false;

                    if (currentDiscardPile != null)
                    {
                        this.Controls.Remove(currentDiscardPile);
                        currentDiscardPile.Dispose();
                        currentDiscardPile = null;
                    }
                }
                else
                {
                    new Lobby(new Player(player.Name)).Show();
                    this.Hide();
                }
            };
            stopTimer.Start();
        }

        private void Game_Load(object sender, EventArgs e) { }
    }
}