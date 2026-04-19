namespace BroScout.Scraping;

public class PlayerSearchResult
{
    public string Name { get; set; } = string.Empty;
    public string? Position { get; set; }
    public string? Club { get; set; }
    public string? Nationality { get; set; }
    public string? Age { get; set; }
    public string? MarketValue { get; set; }
    public string? ProfileUrl { get; set; }
    public string? ImageUrl { get; set; }

    public override string ToString() => $"{Name} ({Club}) - {Position}";
}
