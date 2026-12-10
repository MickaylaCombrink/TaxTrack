using Microsoft.EntityFrameworkCore;
using TaxTrack.Api.Models;

namespace TaxTrack.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<TaxReturn> TaxReturns => Set<TaxReturn>();
    public DbSet<IncomeItem> IncomeItems => Set<IncomeItem>();
    public DbSet<StatusHistory> StatusHistory => Set<StatusHistory>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        // money columns: up to 18 digits, 2 decimal places
        b.Entity<TaxReturn>().Property(x=>x.Deductions).HasPrecision(18,2);
        b.Entity<IncomeItem>().Property(x=>x.Amount).HasPrecision(18,2);
        b.Entity<TaxReturn>().Property(x => x.TaxPaid).HasPrecision(18,2);
    }
}