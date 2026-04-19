namespace BroScout.Data.Models;

public class Suspension
{
    public long Id { get; set; }
    public long PlayerId { get; set; }
    public string? Reason { get; set; }
    public string? Competition { get; set; }
    public string? StartDate { get; set; }
    public string? EndDate { get; set; }
    public int MatchesSuspended { get; set; }
}
