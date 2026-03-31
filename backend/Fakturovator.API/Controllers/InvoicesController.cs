using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fakturovator.API.Data;
using Fakturovator.API.DTOs;
using Fakturovator.API.Models;

namespace Fakturovator.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoicesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public InvoicesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<InvoiceResponse>>> GetInvoices()
    {
        var invoices = await _context.Invoices
            .Include(i => i.SupplierCompany)
            .Include(i => i.CustomerClient)
            .Include(i => i.Items)
            .OrderByDescending(i => i.DateOfIssue)
            .ToListAsync();

        return Ok(invoices.Select(MapToResponse));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<InvoiceResponse>> GetInvoice(int id)
    {
        var invoice = await _context.Invoices
            .Include(i => i.SupplierCompany)
            .Include(i => i.CustomerClient)
            .Include(i => i.Items)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (invoice == null)
        {
            return NotFound();
        }

        return Ok(MapToResponse(invoice));
    }

    [HttpPost]
    public async Task<ActionResult<InvoiceResponse>> CreateInvoice([FromBody] CreateInvoiceRequest request)
    {
        var invoice = new Invoice
        {
            SupplierCompanyId = request.SupplierCompanyId,
            CustomerClientId = request.CustomerClientId,
            InvoiceNumber = request.InvoiceNumber,
            InvoiceType = request.InvoiceType,
            DateOfIssue = request.DateOfIssue,
            DateOfDelivery = request.DateOfDelivery,
            DueDate = request.DueDate,
            OrderNumber = request.OrderNumber,
            ServiceOrSymbol = request.ServiceOrSymbol,
            Currency = request.Currency,
            PaymentMethod = request.PaymentMethod,
            AlreadyPaid = request.AlreadyPaid,
            AlreadyPaidCurrency = request.AlreadyPaidCurrency,
            DiscountPercent = request.DiscountPercent,
            DisplayMessage = request.DisplayMessage,
            Language = request.Language,
            NoteAboveItems = request.NoteAboveItems,
            NoteBeforeItems = request.NoteBeforeItems,
            InternalNote = request.InternalNote,
            IssuedBy = request.IssuedBy,
            Labels = request.Labels,
            InvoiceStyle = request.InvoiceStyle
        };

        foreach (var item in request.Items)
        {
            invoice.Items.Add(new InvoiceItem
            {
                ItemDescription = item.ItemDescription,
                Unit = item.Unit,
                Quantity = item.Quantity,
                PricePerUnit = item.PricePerUnit,
                VatRate = item.VatRate
            });
        }

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync();

        var createdInvoice = await _context.Invoices
            .Include(i => i.SupplierCompany)
            .Include(i => i.CustomerClient)
            .Include(i => i.Items)
            .FirstAsync(i => i.Id == invoice.Id);

        return CreatedAtAction(nameof(GetInvoice), new { id = invoice.Id }, MapToResponse(createdInvoice));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<InvoiceResponse>> UpdateInvoice(int id, [FromBody] UpdateInvoiceRequest request)
    {
        var invoice = await _context.Invoices
            .Include(i => i.Items)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (invoice == null)
        {
            return NotFound();
        }

        invoice.SupplierCompanyId = request.SupplierCompanyId;
        invoice.CustomerClientId = request.CustomerClientId;
        invoice.InvoiceNumber = request.InvoiceNumber;
        invoice.InvoiceType = request.InvoiceType;
        invoice.DateOfIssue = request.DateOfIssue;
        invoice.DateOfDelivery = request.DateOfDelivery;
        invoice.DueDate = request.DueDate;
        invoice.OrderNumber = request.OrderNumber;
        invoice.ServiceOrSymbol = request.ServiceOrSymbol;
        invoice.Currency = request.Currency;
        invoice.PaymentMethod = request.PaymentMethod;
        invoice.AlreadyPaid = request.AlreadyPaid;
        invoice.AlreadyPaidCurrency = request.AlreadyPaidCurrency;
        invoice.DiscountPercent = request.DiscountPercent;
        invoice.DisplayMessage = request.DisplayMessage;
        invoice.Language = request.Language;
        invoice.NoteAboveItems = request.NoteAboveItems;
        invoice.NoteBeforeItems = request.NoteBeforeItems;
        invoice.InternalNote = request.InternalNote;
        invoice.IssuedBy = request.IssuedBy;
        invoice.Labels = request.Labels;
        invoice.InvoiceStyle = request.InvoiceStyle;
        invoice.UpdatedAt = DateTime.UtcNow;

        _context.InvoiceItems.RemoveRange(invoice.Items);
        
        foreach (var item in request.Items)
        {
            invoice.Items.Add(new InvoiceItem
            {
                ItemDescription = item.ItemDescription,
                Unit = item.Unit,
                Quantity = item.Quantity,
                PricePerUnit = item.PricePerUnit,
                VatRate = item.VatRate
            });
        }

        await _context.SaveChangesAsync();

        var updatedInvoice = await _context.Invoices
            .Include(i => i.SupplierCompany)
            .Include(i => i.CustomerClient)
            .Include(i => i.Items)
            .FirstAsync(i => i.Id == id);

        return Ok(MapToResponse(updatedInvoice));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteInvoice(int id)
    {
        var invoice = await _context.Invoices
            .Include(i => i.Items)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (invoice == null)
        {
            return NotFound();
        }

        _context.InvoiceItems.RemoveRange(invoice.Items);
        _context.Invoices.Remove(invoice);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static InvoiceResponse MapToResponse(Invoice invoice)
    {
        decimal subtotal = 0;
        decimal totalVat = 0;
        var itemResponses = new List<InvoiceItemResponse>();

        foreach (var item in invoice.Items.OrderBy(i => i.SortOrder))
        {
            var lineTotal = item.Quantity * item.PricePerUnit;
            var lineVat = lineTotal * item.VatRate / 100;
            var lineTotalWithVat = lineTotal + lineVat;

            subtotal += lineTotal;
            totalVat += lineVat;

            itemResponses.Add(new InvoiceItemResponse
            {
                Id = item.Id,
                ItemDescription = item.ItemDescription,
                Unit = item.Unit,
                Quantity = item.Quantity,
                PricePerUnit = item.PricePerUnit,
                VatRate = item.VatRate,
                LineTotal = lineTotal,
                LineVat = lineVat,
                LineTotalWithVat = lineTotalWithVat
            });
        }

        if (invoice.DiscountPercent > 0)
        {
            var discount = subtotal * invoice.DiscountPercent / 100;
            subtotal -= discount;
        }

        var totalWithVat = subtotal + totalVat;
        var totalDue = totalWithVat - invoice.AlreadyPaid;

        return new InvoiceResponse
        {
            Id = invoice.Id,
            SupplierCompanyId = invoice.SupplierCompanyId,
            SupplierCompanyName = invoice.SupplierCompany?.BusinessName,
            CustomerClientId = invoice.CustomerClientId,
            CustomerClientName = invoice.CustomerClient?.BusinessName,
            InvoiceNumber = invoice.InvoiceNumber,
            InvoiceType = invoice.InvoiceType,
            DateOfIssue = invoice.DateOfIssue,
            DateOfDelivery = invoice.DateOfDelivery,
            DueDate = invoice.DueDate,
            OrderNumber = invoice.OrderNumber,
            ServiceOrSymbol = invoice.ServiceOrSymbol,
            Currency = invoice.Currency,
            PaymentMethod = invoice.PaymentMethod,
            AlreadyPaid = invoice.AlreadyPaid,
            AlreadyPaidCurrency = invoice.AlreadyPaidCurrency,
            DiscountPercent = invoice.DiscountPercent,
            DisplayMessage = invoice.DisplayMessage,
            Language = invoice.Language,
            NoteAboveItems = invoice.NoteAboveItems,
            NoteBeforeItems = invoice.NoteBeforeItems,
            InternalNote = invoice.InternalNote,
            IssuedBy = invoice.IssuedBy,
            Labels = invoice.Labels,
            InvoiceStyle = invoice.InvoiceStyle,
            Items = itemResponses,
            Subtotal = Math.Round(subtotal, 2),
            TotalVat = Math.Round(totalVat, 2),
            TotalWithVat = Math.Round(totalWithVat, 2),
            TotalDue = Math.Round(totalDue, 2),
            CreatedAt = invoice.CreatedAt,
            UpdatedAt = invoice.UpdatedAt
        };
    }
}