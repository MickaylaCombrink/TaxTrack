using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaxTrack.Api.Data;
using TaxTrack.Api.Models;

namespace TaxTrack.Api.Controllers;

// DTO = the shape of data the client sends us
public record IncomeDto(string Source, decimal Amount);
public record CreateReturnDto(string TaxpayerName, int TaxYear, decimal Deductions, List<IncomeDto> Income);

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

    [HttpGet("{id}")]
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
}