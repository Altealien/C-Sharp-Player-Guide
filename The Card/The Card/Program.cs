CardColor[] colors = [CardColor.Red, CardColor.Green, CardColor.Blue, CardColor.Yellow];
CardRank[] ranks = [CardRank.One, CardRank.Two, CardRank.Three, CardRank.Four, CardRank.Five, CardRank.Six, CardRank.Seven, CardRank.Eight, CardRank.Nine, CardRank.Ten, CardRank.Dollar, CardRank.Percentage, CardRank.Exponential, CardRank.Ampersand];

foreach (CardColor color in colors)
{
    foreach (CardRank rank in ranks)
    {
        Card card = new(color, rank);
        if(card.IsSymbol()) Console.WriteLine($"The {card.Color} {card.Rank} is a Symbol Card.");
        if(card.IsNumber()) Console.WriteLine($"The {card.Color} {card.Rank} is a Number Card.");
    }
}
Console.ReadKey();

class Card
{
    public CardColor Color { get; }
    public CardRank Rank { get; }
    public Card(CardColor color, CardRank rank)
    {
        Color = color;
        Rank = rank;
    }
    public bool IsSymbol() => Rank == CardRank.Dollar || Rank == CardRank.Percentage || Rank == CardRank.Exponential || Rank == CardRank.Ampersand;
    public bool IsNumber() => !IsSymbol();
}

enum CardColor { Red, Green, Blue, Yellow }
enum CardRank { One, Two, Three, Four, Five, Six, Seven, Eight, Nine, Ten, Dollar, Percentage, Exponential, Ampersand }