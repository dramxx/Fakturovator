using System.ComponentModel.DataAnnotations;

namespace Fakturovator.API.DTOs;

public class CreateInvoiceRequest
{
    [Required]
    public int SupplierCompanyId { get; set; }

    [Required]
    public int CustomerClientId { get; set; }

    [Required]
    [StringLength(50)]
    public string InvoiceNumber { get; set; } = string.Empty;

    [StringLength(50)]
    public string InvoiceType { get; set; } = "Invoice";

    public DateTime DateOfIssue { get; set; }

    public DateTime? DateOfDelivery { get; set; }

    public DateTime? DueDate { get; set; }

    [StringLength(50)]
    public string? OrderNumber { get; set; }

    [StringLength(50)]
    public string? ServiceOrSymbol { get; set; }

    [StringLength(10)]
    public string Currency { get; set; } = "EUR";

    [StringLength(50)]
    public string? PaymentMethod { get; set; }

    public decimal AlreadyPaid { get; set; }

    [StringLength(10)]
    public string? AlreadyPaidCurrency { get; set; }

    [Range(0, 100)]
    public decimal DiscountPercent { get; set; }

    public string? DisplayMessage { get; set; }

    [StringLength(10)]
    public string? Language { get; set; }

    public string? NoteAboveItems { get; set; }

    public string? NoteBeforeItems { get; set; }

    public string? InternalNote { get; set; }

    [StringLength(100)]
    public string? IssuedBy { get; set; }

    [StringLength(100)]
    public string? Labels { get; set; }

    [StringLength(50)]
    public string? InvoiceStyle { get; set; }

    [Required]
    public List<CreateInvoiceItemRequest> Items { get; set; } = new();
}

public class CreateInvoiceItemRequest
{
    [Required]
    public string ItemDescription { get; set; } = string.Empty;

    [StringLength(20)]
    public string Unit { get; set; } = "ks";

    [Range(0, 999999)]
    public decimal Quantity { get; set; }

    [Range(0, 999999999)]
    public decimal PricePerUnit { get; set; }

    [Range(0, 100)]
    public decimal VatRate { get; set; }
}

public class UpdateInvoiceRequest : CreateInvoiceRequest { }

public class InvoiceResponse
{
    public int Id { get; set; }
    public int SupplierCompanyId { get; set; }
    public string? SupplierCompanyName { get; set; }
    public int CustomerClientId { get; set; }
    public string? CustomerClientName { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public string InvoiceType { get; set; } = string.Empty;
    public DateTime DateOfIssue { get; set; }
    public DateTime? DateOfDelivery { get; set; }
    public DateTime? DueDate { get; set; }
    public string? OrderNumber { get; set; }
    public string? ServiceOrSymbol { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string? PaymentMethod { get; set; }
    public decimal AlreadyPaid { get; set; }
    public string? AlreadyPaidCurrency { get; set; }
    public decimal DiscountPercent { get; set; }
    public string? DisplayMessage { get; set; }
    public string? Language { get; set; }
    public string? NoteAboveItems { get; set; }
    public string? NoteBeforeItems { get; set; }
    public string? InternalNote { get; set; }
    public string? IssuedBy { get; set; }
    public string? Labels { get; set; }
    public string? InvoiceStyle { get; set; }
    public List<InvoiceItemResponse> Items { get; set; } = new();
    public decimal Subtotal { get; set; }
    public decimal TotalVat { get; set; }
    public decimal TotalWithVat { get; set; }
    public decimal TotalDue { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class InvoiceItemResponse
{
    public int Id { get; set; }
    public string ItemDescription { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal PricePerUnit { get; set; }
    public decimal VatRate { get; set; }
    public decimal LineTotal { get; set; }
    public decimal LineVat { get; set; }
    public decimal LineTotalWithVat { get; set; }
}