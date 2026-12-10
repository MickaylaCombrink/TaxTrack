using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaxTrack.Api.Data;
using TaxTrack.Api.Models;
using TaxTrack.Api.Services;

namespace TaxTrack.Api.Controllers;

// DTO = the shape of data the client sends us
public record IncomeDto(string Source, decimal Amount);
public record CreateReturnDto(string TaxpayerName, int TaxYear, decimal Deductions, decimal TaxPaid, List<IncomeDto> Income);

public record ReviewDto(bool Approve, string? Reason);

[ApiController]
[Route("api/returns")]
public class TaxReturnsController : ControllerBase
{
    private readonly AppDbContext _db;

    public TaxReturnsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var returns = await _db.TaxReturns.Include(r => r.IncomeItems).ToListAsync();
        return Ok(returns);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.TaxReturns
            .Include(r => r.IncomeItems)
            .Include(r => r.History)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateReturnDto dto)
    {
        if(string.IsNullOrWhiteSpace(dto.TaxpayerName))
        return BadRequest("Taxpayer name is required.");
        
        var taxReturn = new TaxReturn
        {
            TaxPayerName = dto.TaxpayerName,
            TaxYear = dto.TaxYear,
            Deductions = dto.Deductions,
            TaxPaid = dto.TaxPaid,
            IncomeItems = dto.Income.Select(i => new IncomeItem
            {
                Source = i.Source,
                Amount = i.Amount
            }).ToList()
        };
        taxReturn.History.Add(new StatusHistory{Status = "Draft"});

        _db.TaxReturns.Add(taxReturn);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = taxReturn.Id }, taxReturn);
    }

    // 3 more methods
    [HttpGet("{id:int}/assessment")]
    public async Task<IActionResult> GetAssessment(int id)
    {
        var r = await _db.TaxReturns.Include(x => x.IncomeItems).FirstOrDefaultAsync(x => x.Id == id);
        if(r == null) return NotFound();

        var total = r.IncomeItems.Sum(i => i.Amount);
        return Ok(TaxCalculator.Calculate(total, r.Deductions, r.TaxPaid));
    }

    // another method
    [HttpPost("{id:int}/submit")]
    public async Task<IActionResult> Submit(int id)
    {
        var r = await _db.TaxReturns.FindAsync(id);
        if(r == null) return NotFound();

        if(r.Status != "Draft" && r.Status != "Rejected") return BadRequest($"Cannot submit a return that is {r.Status}.");


        r.Status = "Submitted";
        _db.StatusHistory.Add(new StatusHistory { TaxReturnId = id, Status = "Submitted" });
        await _db.SaveChangesAsync();
        return Ok(new{r.Id, r.Status});
    }

    //last method
    [HttpPost("{id:int}/review")]
    public async Task<IActionResult> Review(int id, ReviewDto dto)
    {
        var r = await _db.TaxReturns.FindAsync(id);
        if(r == null) return NotFound();

        if(r.Status != "Submitted") return BadRequest($"Cannot review a return that is {r.Status}.");

        if(dto.Approve)
        {
            r.Status = "Approved";
            _db.StatusHistory.Add(new StatusHistory { TaxReturnId = id, Status = "Approved" });
        }
        else
        {
            r.Status = "Rejected";
            _db.StatusHistory.Add(new StatusHistory { TaxReturnId = id, Status = "Rejected", Reason = dto.Reason });
        }

        await _db.SaveChangesAsync();
        return Ok(new{r.Id, r.Status});
    }
}
// Why the checks: a return can't skip stages, so it goes Draft → Submitted → Approved or Rejected. This kind of rule is what you'll meet in the SARS project.