namespace TaxTrack.Api.Models;

public class IncomeItem
{
    public int Id{ get; set; }
    public int TaxReturnId{get; set; } // links back to the return
    public string Source{get; set; } = "";
    public decimal Amount{get; set; }
}