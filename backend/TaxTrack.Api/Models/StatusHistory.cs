namespace TaxTrack.Api.Models;

public class StatusHistory
{
    public int Id{ get; set; }
    public int TaxReturnId{get; set; } 
    public string Status{get; set; } = "";
    public string? Reason{get; set; } // ? means it can be empty
    public DateTime ChangedAt{get; set; } = DateTime.UtcNow;
}