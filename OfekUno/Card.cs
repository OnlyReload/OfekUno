public class UnoCard
{
    // We use strings for easy comparison and UI display
    public string Color { get; set; } // Red, Blue, Yellow, Green, Wild
    public string Value { get; set; } // 0-9, Skip, DrawTwo, Wild, WildDrawFour

    public UnoCard(string color, string value)
    {
        Color = color;
        Value = value;
    }

    // This helps when we want to display the card on a Button text
    public override string ToString()
    {
        if (Color == "Wild") return Value;
        return $"{Color} {Value}";
    }
}