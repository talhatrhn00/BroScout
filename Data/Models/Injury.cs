namespace BroScout.Data.Models;

public class Injury
{
    public long Id { get; set; }
    public long PlayerId { get; set; }
    public string? InjuryType { get; set; }
    public string? StartDate { get; set; }
    public string? EndDate { get; set; }
    public int DaysMissed { get; set; }
    public int GamesMissed { get; set; }
}
