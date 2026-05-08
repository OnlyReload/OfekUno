namespace OfekUno
{
    partial class Game
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.playerCardsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.welcome = new System.Windows.Forms.Label();
            this.draw = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // playerCardsPanel
            // 
            this.playerCardsPanel.Location = new System.Drawing.Point(120, 763);
            this.playerCardsPanel.Margin = new System.Windows.Forms.Padding(10, 9, 10, 9);
            this.playerCardsPanel.Name = "playerCardsPanel";
            this.playerCardsPanel.Size = new System.Drawing.Size(2296, 484);
            this.playerCardsPanel.TabIndex = 0;
            // 
            // welcome
            // 
            this.welcome.AutoSize = true;
            this.welcome.Location = new System.Drawing.Point(317, 316);
            this.welcome.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.welcome.Name = "welcome";
            this.welcome.Size = new System.Drawing.Size(100, 37);
            this.welcome.TabIndex = 1;
            this.welcome.Text = "label1";
            // 
            // draw
            // 
            this.draw.Location = new System.Drawing.Point(2150, 211);
            this.draw.Margin = new System.Windows.Forms.Padding(10, 9, 10, 9);
            this.draw.Name = "draw";
            this.draw.Size = new System.Drawing.Size(266, 245);
            this.draw.TabIndex = 2;
            this.draw.Text = "Draw Card";
            this.draw.UseVisualStyleBackColor = true;
            this.draw.Click += new System.EventHandler(this.draw_Click);
            // 
            // Game
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(19F, 37F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2533, 1281);
            this.Controls.Add(this.draw);
            this.Controls.Add(this.welcome);
            this.Controls.Add(this.playerCardsPanel);
            this.Margin = new System.Windows.Forms.Padding(10, 9, 10, 9);
            this.Name = "Game";
            this.Text = "Game";
            this.Load += new System.EventHandler(this.Game_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel playerCardsPanel;
        private System.Windows.Forms.Label welcome;
        private System.Windows.Forms.Button draw;
    }
}