namespace TaxTrack.Api.Services;

public record TaxResult(
    decimal TotalIncome,
    decimal TaxableIncome,
    decimal TaxDue,
    decimal TaxPaid,
    decimal RefundOrOwing
);  // positive = refund, negative = amount owing

public static class TaxCalculator
{
    // Made-up brackets for practice:
    // up to 100,000 -> 10%
    // 100,001 to 300,000 -> 10,000 + 20% of the amount above 100,000
    // above 300,000 -> 50,000 + 30% of the amount above 300,000

    public static decimal CalculateTax(decimal taxableIncome)
    {
        if(taxableIncome <= 0) return 0;
        if(taxableIncome <= 100_000) return taxableIncome * 0.10m;
        if(taxableIncome <= 300_000) return 10_000 + (taxableIncome - 100_000) * 0.20m;
        return 50_000 + (taxableIncome - 300_000) * 0.30m;
        // the m after the number means "this is a decimal literal" (not double)
        // always use for money
    }

    public static TaxResult Calculate(decimal totalIncome, decimal deductions, decimal taxPaid)
    {
        var taxable = Math.Max(0, totalIncome - deductions); //never below 0
        var due = CalculateTax(taxable);
        return new TaxResult(totalIncome, taxable, due, taxPaid, taxPaid - due);
    }
}