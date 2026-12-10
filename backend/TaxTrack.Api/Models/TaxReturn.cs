namespace TaxTrack.Api.Models;

public class TaxReturn
{
    public int Id{ get; set; }
    public string TaxPayerName{get; set; }="";
    public int TaxYear{get; set; }
    public decimal Deductions{get; set; }
    public decimal TaxPaid{get; set; }
    public string Status{get; set; }="Draft";

    public List<IncomeItem> IncomeItems{get; set; }= new();
    public List<StatusHistory> History{get; set; }= new();

}