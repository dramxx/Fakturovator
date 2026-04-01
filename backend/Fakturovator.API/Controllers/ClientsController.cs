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
public class ClientsController : AuthorizedControllerBase
{
    private readonly ApplicationDbContext _context;

    public ClientsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClientResponse>>> GetClients()
    {
        var userId = GetUserId();
        var clients = await _context.Clients
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        return Ok(clients);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ClientResponse>> GetClient(int id)
    {
        var userId = GetUserId();
        var client = await _context.Clients.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

        if (client == null)
        {
            return NotFound();
        }

        return Ok(client);
    }

    [HttpPost]
    public async Task<ActionResult<ClientResponse>> CreateClient([FromBody] CreateClientRequest request)
    {
        var userId = GetUserId();
        var client = new Client
        {
            BusinessName = request.BusinessName,
            Street = request.Street,
            City = request.City,
            ZIP = request.ZIP,
            State = request.State,
            CompanyIdICO = request.CompanyIdICO,
            TaxNumberDIC = request.TaxNumberDIC,
            VatIdICDPH = request.VatIdICDPH,
            Email = request.Email,
            Details = request.Details,
            DeliveryBusinessName = request.DeliveryBusinessName,
            DeliveryStreet = request.DeliveryStreet,
            DeliveryCity = request.DeliveryCity,
            DeliveryZIP = request.DeliveryZIP,
            DeliveryState = request.DeliveryState,
            TotalDiscountPercent = request.TotalDiscountPercent,
            DueDateDays = request.DueDateDays,
            DefaultPriceLevel = request.DefaultPriceLevel,
            DefaultPaymentMethod = request.DefaultPaymentMethod,
            DefaultLanguage = request.DefaultLanguage,
            DefaultCurrency = request.DefaultCurrency,
            NoteAboveItems = request.NoteAboveItems,
            NoteBelowItems = request.NoteBelowItems,
            UserId = userId
        };

        _context.Clients.Add(client);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetClient), new { id = client.Id }, client);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ClientResponse>> UpdateClient(int id, [FromBody] UpdateClientRequest request)
    {
        var userId = GetUserId();
        var client = await _context.Clients.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

        if (client == null)
        {
            return NotFound();
        }

        client.BusinessName = request.BusinessName;
        client.Street = request.Street;
        client.City = request.City;
        client.ZIP = request.ZIP;
        client.State = request.State;
        client.CompanyIdICO = request.CompanyIdICO;
        client.TaxNumberDIC = request.TaxNumberDIC;
        client.VatIdICDPH = request.VatIdICDPH;
        client.Email = request.Email;
        client.Details = request.Details;
        client.DeliveryBusinessName = request.DeliveryBusinessName;
        client.DeliveryStreet = request.DeliveryStreet;
        client.DeliveryCity = request.DeliveryCity;
        client.DeliveryZIP = request.DeliveryZIP;
        client.DeliveryState = request.DeliveryState;
        client.TotalDiscountPercent = request.TotalDiscountPercent;
        client.DueDateDays = request.DueDateDays;
        client.DefaultPriceLevel = request.DefaultPriceLevel;
        client.DefaultPaymentMethod = request.DefaultPaymentMethod;
        client.DefaultLanguage = request.DefaultLanguage;
        client.DefaultCurrency = request.DefaultCurrency;
        client.NoteAboveItems = request.NoteAboveItems;
        client.NoteBelowItems = request.NoteBelowItems;
        client.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(client);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteClient(int id)
    {
        var userId = GetUserId();
        var client = await _context.Clients.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

        if (client == null)
        {
            return NotFound();
        }

        _context.Clients.Remove(client);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}