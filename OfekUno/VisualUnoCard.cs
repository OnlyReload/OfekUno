using System.Drawing;
using System.Windows.Forms;

public class VisualUnoCard : Button
{
    // This connects the Visual Button to your Data Class
    public UnoCard CardData { get; private set; }

    public VisualUnoCard(UnoCard card)
    {
        CardData = card;
        this.Text = card.Value; // e.g., "7" or "Skip"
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
            case "Wild": this.BackColor = Color.Black; this.ForeColor = Color.White; break;
        }
    }
}