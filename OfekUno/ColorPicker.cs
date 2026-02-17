using System;
using System.Drawing;
using System.Windows.Forms;

namespace OfekUno
{
    // We inherit from Form, but we define the UI in the Constructor, not the Designer
    public class ColorPicker : Form
    {
        public string SelectedColor { get; private set; }

        public ColorPicker()
        {
            // Set window properties
            this.Text = "Choose a Color";
            this.Size = new Size(250, 280);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ControlBox = false; // Player MUST pick a color

            string[] colors = { "Red", "Blue", "Yellow", "Green" };
            Color[] bgColors = { Color.Crimson, Color.RoyalBlue, Color.Gold, Color.ForestGreen };

            for (int i = 0; i < colors.Length; i++)
            {
                Button btn = new Button();
                btn.Text = colors[i];
                btn.BackColor = bgColors[i];
                btn.ForeColor = (colors[i] == "Yellow") ? Color.Black : Color.White;
                btn.Size = new Size(100, 100);

                // Grid layout: 2 buttons per row
                int x = (i % 2) * 110 + 20;
                int y = (i / 2) * 110 + 20;
                btn.Location = new Point(x, y);

                btn.FlatStyle = FlatStyle.Flat;
                btn.Font = new Font("Arial", 10, FontStyle.Bold);

                // When clicked, save the color and close the popup
                string colorName = colors[i];
                btn.Click += (s, e) =>
                {
                    SelectedColor = colorName;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                };

                this.Controls.Add(btn);
            }
        }
    }
}