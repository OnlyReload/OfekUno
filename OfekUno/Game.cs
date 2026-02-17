using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
// game finished. need to add login.
namespace OfekUno
{
    public partial class Game : Form
    {
        private Player player;
        private bool isListening = true;
        string[] currTopCard;
        private VisualUnoCard currentDiscardPile;

        public Game(Player player)
        {
            InitializeComponent();
            this.player = player;

            playerCardsPanel.WrapContents = false;
            playerCardsPanel.AutoScroll = true;

            // Ensure welcome text is on top from the start
            welcome.BringToFront();

            Thread listeningThread = new Thread(ListenToServer);
            listeningThread.IsBackground = true;
            listeningThread.Start();
        }

        private void ListenToServer()
        {
            try
            {
                string message;
                while (isListening && ClientSocket.Reader != null && (message = ClientSocket.Reader.ReadLine()) != null)
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        ProcessMessage(message);
                    });
                }
            }
            catch { }
        }

        private System.Windows.Forms.Timer confettiTimer;
        private System.Windows.Forms.Timer stopTimer;
        private Random confettiRng = new Random();

        public void DeclareWinner(string winnerName)
        {
            welcome.Text = $"{winnerName} HAS WON!!";
            welcome.ForeColor = Color.Gold;
            welcome.Font = new Font("Arial", 28, FontStyle.Bold);
            welcome.TextAlign = ContentAlignment.MiddleCenter;

            // CRITICAL: Bring to front so confetti falls BEHIND the text
            welcome.BringToFront();

            confettiTimer = new System.Windows.Forms.Timer();
            confettiTimer.Interval = 100;
            confettiTimer.Tick += (s, e) =>
            {
                Panel p = new Panel();
                p.Width = confettiRng.Next(8, 15);
                p.Height = confettiRng.Next(8, 15);
                Color[] colors = { Color.Red, Color.Blue, Color.Yellow, Color.Green, Color.Purple, Color.HotPink, Color.Cyan };
                p.BackColor = colors[confettiRng.Next(colors.Length)];
                p.Location = new Point(confettiRng.Next(0, this.Width), -20);

                this.Controls.Add(p);

                // We DON'T call BringToFront on the confetti here, 
                // because we want it to stay behind the 'welcome' label.
                // But we want it above the background, so:
                p.SendToBack();
                // Note: In WinForms, the newest control is usually on top, 
                // so we keep 'welcome' at the front explicitly.
                welcome.BringToFront();

                System.Windows.Forms.Timer fallTimer = new System.Windows.Forms.Timer();
                fallTimer.Interval = 30;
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

            stopTimer = new System.Windows.Forms.Timer();
            stopTimer.Interval = 10000;
            stopTimer.Tick += (s, e) =>
            {
                confettiTimer.Stop();
                stopTimer.Stop();
                confettiTimer.Dispose();
                stopTimer.Dispose();
                MessageBox.Show("Game Finished!", "Victory");
            };
            stopTimer.Start();
        }

        private void ProcessMessage(string message)
        {
            string[] parts = message.Split('|');
            string command = parts[0];

            switch (command)
            {
                case "MSG":
                    welcome.Text = parts[1];
                    welcome.BringToFront();
                    break;

                case "HAND":
                    UpdateHand(parts[1]);
                    break;

                case "START":
                    UpdateTopCardVisual(parts[1]);
                    welcome.Text = "Game Started!";
                    welcome.BringToFront();
                    break;

                case "ADD":
                    int pID = int.Parse(parts[1]);
                    if (Login.MyPlayerId == pID)
                    {
                        AddNewCardToHand(parts[2]);
                    }
                    break;

                case "WON":
                    int winIdx = int.Parse(parts[1]);
                    DeclareWinner("Player " + winIdx.ToString());
                    break;

                case "TURN":
                    int turnIndex = int.Parse(parts[1]);
                    UpdateTopCardVisual(parts[2]);

                    if (Login.MyPlayerId == turnIndex)
                    {
                        welcome.Text = "YOUR TURN!";
                        welcome.ForeColor = Color.Green;
                        playerCardsPanel.Enabled = true;
                        draw.Enabled = true;
                    }
                    else
                    {
                        welcome.Text = "Opponent's Turn...";
                        welcome.ForeColor = Color.Red;
                        playerCardsPanel.Enabled = false;
                        draw.Enabled = false;
                    }
                    welcome.BringToFront();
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
            UnoCard cardData = new UnoCard(cardParts[0], cardParts[1]);
            currentDiscardPile = new VisualUnoCard(cardData);
            currentDiscardPile.Location = new Point(350, 50);
            this.Controls.Add(currentDiscardPile);

            // Keep the card visible, but under the welcome text
            currentDiscardPile.BringToFront();
            welcome.BringToFront();
        }

        private void AddNewCardToHand(string cardText)
        {
            UnoCard cardObj = ParseCardString(cardText);
            if (cardObj != null)
            {
                player.Hand.Add(cardObj);
                AddCardToPanel(cardObj);
            }
        }

        private void UpdateHand(string cardString)
        {
            string[] cardStrings = cardString.Split(',');
            playerCardsPanel.Controls.Clear();
            player.Hand.Clear();

            foreach (string cStr in cardStrings)
            {
                UnoCard cardObj = ParseCardString(cStr);
                if (cardObj != null)
                {
                    player.Hand.Add(cardObj);
                    AddCardToPanel(cardObj);
                }
            }
        }

        private void AddCardToPanel(UnoCard card)
        {
            VisualUnoCard visualCard = new VisualUnoCard(card);
            visualCard.Margin = new Padding(0, 0, -30, 0);
            visualCard.Click += VisualCard_Click;
            playerCardsPanel.Controls.Add(visualCard);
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
                            ClientSocket.Send("WIN");
                        }

                        playerCardsPanel.Enabled = false;
                        draw.Enabled = false;
                        ClientSocket.Send($"PLAY|{WildnColor} {myCard.Value}");
                        return;
                    }
                    else return;
                }
            }

            if (myCard.Color == topCard.Color || myCard.Value == topCard.Value)
            {
                clickedCard.Enabled = false;
                playerCardsPanel.Controls.Remove(clickedCard);

                if (playerCardsPanel.Controls.Count == 0)
                {
                    ClientSocket.Send("WIN");
                }

                ClientSocket.Send($"PLAY|{clickedCard.CardData}");
                playerCardsPanel.Enabled = false;
                draw.Enabled = false;
            }
            else
            {
                MessageBox.Show("Invalid Move! You must match " + topCard.ToString());
            }
        }

        private UnoCard ParseCardString(string cardText)
        {
            string[] parts = cardText.Split(' ');
            if (parts.Length >= 2) return new UnoCard(parts[0], parts[1]);
            return null;
        }

        private void draw_Click(object sender, EventArgs e)
        {
            ClientSocket.Send($"DRAW");
        }
    }
}