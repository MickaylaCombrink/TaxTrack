using TaxTrack.Api.Services;

namespace TaxTrack.Tests;

public class TaxCalculatorTests
{
    [Theory]
    [InlineData(0,0)]
    [InlineData(80000, 8000)]
    [InlineData(100000, 10000)]
    [InlineData(300000, 50000)]
    [InlineData(400000, 80000)]

    public void CalculateTax_GivesExpectedAmount(int taxable, int expected)
    {
        Assert.Equal((decimal)expected, TaxCalculator.CalculateTax(taxable));
    }

    [Fact]
    public void Calculate_DeductionsLArgerThanIncome_TaxableIsZero()
    {
        var result = TaxCalculator.Calculate(10000m, 20000m, 0m);
        Assert.Equal(0m, result.TaxableIncome);
        Assert.Equal(0m, result.TaxDue);
    }

     [Fact]
    public void Calculate_TaxPaidAboveTaxDue_GivesRefund()
    {
        var result = TaxCalculator.Calculate(350000m, 50000m, 55000m);
        Assert.Equal(5000m, result.RefundOrOwing);
    }

    [Fact]
    public void Calculate_TaxPaidBelowTaxDue_GivesAmountOwing()
    {
        var result = TaxCalculator.Calculate(350000m, 50000m, 40000m);
        Assert.Equal(-10000m, result.RefundOrOwing);
    }
}