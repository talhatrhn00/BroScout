namespace BroScout.Data.Models;

public class MarketValue
{
    public long Id { get; set; }
    public long PlayerId { get; set; }
    public string? Date { get; set; }
    public string? Value { get; set; }
    public string? Club { get; set; }
}
