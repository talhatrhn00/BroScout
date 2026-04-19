namespace BroScout.Data.Models;

public class Transfer
{
    public long Id { get; set; }
    public long PlayerId { get; set; }
    public string? TransferDate { get; set; }
    public string? FromClub { get; set; }
    public string? ToClub { get; set; }
    public string? TransferFee { get; set; }
    public string? TransferType { get; set; }
}
