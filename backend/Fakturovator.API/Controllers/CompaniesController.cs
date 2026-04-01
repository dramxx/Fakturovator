using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fakturovator.API.Data;
using Fakturovator.API.DTOs;
using Fakturovator.API.Models;

namespace Fakturovator.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CompaniesController : AuthorizedControllerBase
{
    private readonly ApplicationDbContext _context;

    public CompaniesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CompanyResponse>>> GetCompanies()
    {
        var userId = GetUserId();
        var companies = await _context.Companies
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        return Ok(companies);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CompanyResponse>> GetCompany(int id)
    {
        var userId = GetUserId();
        var company = await _context.Companies.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

        if (company == null)
        {
            return NotFound();
        }

        return Ok(company);
    }

    [HttpPost]
    public async Task<ActionResult<CompanyResponse>> CreateCompany([FromBody] CreateCompanyRequest request)
    {
        var userId = GetUserId();
        var company = new Company
        {
            BusinessName = request.BusinessName,
            Street = request.Street,
            City = request.City,
            ZIP = request.ZIP,
            State = request.State,
            CompanyIdICO = request.CompanyIdICO,
            TaxNumberDIC = request.TaxNumberDIC,
            VatIdICDPH = request.VatIdICDPH,
            VatPayer = request.VatPayer,
            Phone = request.Phone,
            Email = request.Email,
            Website = request.Website,
            DefaultBankAccount = request.DefaultBankAccount,
            NoteAboveItems = request.NoteAboveItems,
            NoteBelowItems = request.NoteBelowItems,
            IssuedBy = request.IssuedBy,
            Details = request.Details,
            UserId = userId
        };

        _context.Companies.Add(company);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCompany), new { id = company.Id }, company);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<CompanyResponse>> UpdateCompany(int id, [FromBody] UpdateCompanyRequest request)
    {
        var userId = GetUserId();
        var company = await _context.Companies.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

        if (company == null)
        {
            return NotFound();
        }

        company.BusinessName = request.BusinessName;
        company.Street = request.Street;
        company.City = request.City;
        company.ZIP = request.ZIP;
        company.State = request.State;
        company.CompanyIdICO = request.CompanyIdICO;
        company.TaxNumberDIC = request.TaxNumberDIC;
        company.VatIdICDPH = request.VatIdICDPH;
        company.VatPayer = request.VatPayer;
        company.Phone = request.Phone;
        company.Email = request.Email;
        company.Website = request.Website;
        company.DefaultBankAccount = request.DefaultBankAccount;
        company.NoteAboveItems = request.NoteAboveItems;
        company.NoteBelowItems = request.NoteBelowItems;
        company.IssuedBy = request.IssuedBy;
        company.Details = request.Details;
        company.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(company);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCompany(int id)
    {
        var userId = GetUserId();
        var company = await _context.Companies.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

        if (company == null)
        {
            return NotFound();
        }

        _context.Companies.Remove(company);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
