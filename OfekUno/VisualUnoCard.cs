using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class VisualUnoCard : Button
{
    public UnoCard CardData { get; private set; }

    public VisualUnoCard(UnoCard card)
    {
        CardData = card;
        this.Text = card.Value;
        this.Size = new Size(70, 100);
        this.Font = new Font("Arial", 12, FontStyle.Bold);
        this.FlatStyle = FlatStyle.Flat;
        this.FlatAppearance.BorderSize = 2;

        SetCardColor(card.Color);
    }

    private void SetCardColor(string color)
    {
        switch (color)
        {
            case "Red": this.BackColor = Color.Crimson; this.ForeColor = Color.White; break;
            case "Blue": this.BackColor = Color.RoyalBlue; this.ForeColor = Color.White; break;
            case "Yellow": this.BackColor = Color.Gold; this.ForeColor = Color.Black; break;
            case "Green": this.BackColor = Color.ForestGreen; this.ForeColor = Color.White; break;
            case "Wild":
                this.BackColor = Color.Black; // Fallback
                this.ForeColor = Color.White;
                break;
        }
    }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        // If it's not the gradient card, let Windows draw it normally
        if (CardData.Color != "Wild")
        {
            base.OnPaint(pevent);
            return;
        }

        Graphics g = pevent.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Create the 4-color gradient for the "Wild" card
        using (LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle, Color.Empty, Color.Empty, 45f))
        {
            ColorBlend cb = new ColorBlend();
            cb.Positions = new[] { 0f, 0.33f, 0.66f, 1f };
            cb.Colors = new[] { Color.Crimson, Color.Gold, Color.ForestGreen, Color.RoyalBlue };
            brush.InterpolationColors = cb;

            g.FillRectangle(brush, this.ClientRectangle);
        }

        // Draw the black border
        using (Pen p = new Pen(Color.Black, 2))
        {
            g.DrawRectangle(p, 1, 1, this.Width - 2, this.Height - 2);
        }

        // Draw the text (Value) on top
        TextRenderer.DrawText(g, this.Text, this.Font, this.ClientRectangle, this.ForeColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}