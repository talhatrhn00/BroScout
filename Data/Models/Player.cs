namespace BroScout.Data.Models;

public class Player
{
    public long Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? ShortName { get; set; }
    public string? DateOfBirth { get; set; }
    public string? Nationality { get; set; }
    public string? SecondNationality { get; set; }
    public string? PlaceOfBirth { get; set; }
    public int? Height { get; set; }
    public int? Weight { get; set; }
    public string? PreferredFoot { get; set; }
    public string? Position { get; set; }
    public string? DetailedPosition { get; set; }
    public string? CurrentClub { get; set; }
    public string? CurrentClubSince { get; set; }
    public string? ContractExpiry { get; set; }
    public int? ShirtNumber { get; set; }
    public string? MarketValue { get; set; }
    public string? AgentName { get; set; }
    public string? TransfermarktUrl { get; set; }
    public byte[]? PhotoData { get; set; }
    public string? LastUpdated { get; set; }
    public string? Notes { get; set; }

    // Computed properties
    public int Age
    {
        get
        {
            if (DateTime.TryParse(DateOfBirth, out var dob))
            {
                var today = DateTime.Today;
                var age = today.Year - dob.Year;
                if (dob > today.AddYears(-age)) age--;
                return age;
            }
            return 0;
        }
    }

    public override string ToString() => FullName;
}
