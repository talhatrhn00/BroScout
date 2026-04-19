namespace BroScout.Data.Models;

public class SeasonStat
{
    public long Id { get; set; }
    public long PlayerId { get; set; }
    public string Season { get; set; } = string.Empty;
    public string? Competition { get; set; }
    public string? Club { get; set; }
    public int Appearances { get; set; }
    public int Goals { get; set; }
    public int Assists { get; set; }
    public int YellowCards { get; set; }
    public int SecondYellowCards { get; set; }
    public int RedCards { get; set; }
    public int MinutesPlayed { get; set; }
    public int SubstitutionsOn { get; set; }
    public int SubstitutionsOff { get; set; }
    public int PenaltiesScored { get; set; }
    public int CleanSheets { get; set; }
    public int GoalsConceded { get; set; }
    public int OwnGoals { get; set; }
    public bool IsCurrent { get; set; }
}
