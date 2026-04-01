using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fakturovator.API.Models;

public class Invoice
{
    [Key]
    public int Id { get; set; }

    public int SupplierCompanyId { get; set; }

    [ForeignKey(nameof(SupplierCompanyId))]
    public Company? SupplierCompany { get; set; }

    public int CustomerClientId { get; set; }

    [ForeignKey(nameof(CustomerClientId))]
    public Client? CustomerClient { get; set; }

    [MaxLength(50)]
    public string InvoiceNumber { get; set; } = string.Empty;

    [MaxLength(50)]
    public string InvoiceType { get; set; } = "Invoice";

    public DateTime DateOfIssue { get; set; } = DateTime.UtcNow;

    public DateTime? DateOfDelivery { get; set; }

    public DateTime? DueDate { get; set; }

    [MaxLength(50)]
    public string? OrderNumber { get; set; }

    [MaxLength(50)]
    public string? ServiceOrSymbol { get; set; }

    [MaxLength(10)]
    public string Currency { get; set; } = "EUR";

    [MaxLength(50)]
    public string? PaymentMethod { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal AlreadyPaid { get; set; } = 0;

    [MaxLength(10)]
    public string? AlreadyPaidCurrency { get; set; }

    [Column(TypeName = "decimal(5,2)")]
    public decimal DiscountPercent { get; set; } = 0;

    public string? DisplayMessage { get; set; }

    [MaxLength(10)]
    public string? Language { get; set; }

    public string? NoteAboveItems { get; set; }

    public string? NoteBeforeItems { get; set; }

    public string? InternalNote { get; set; }

    [MaxLength(100)]
    public string? IssuedBy { get; set; }

    [MaxLength(100)]
    public string? Labels { get; set; }

    [MaxLength(50)]
    public string? InvoiceStyle { get; set; }

    public ICollection<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public int UserId { get; set; }
}

public class InvoiceItem
{
    [Key]
    public int Id { get; set; }

    public int InvoiceId { get; set; }

    [ForeignKey(nameof(InvoiceId))]
    public Invoice? Invoice { get; set; }

    public string ItemDescription { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Unit { get; set; } = "ks";

    [Column(TypeName = "decimal(18,4)")]
    public decimal Quantity { get; set; } = 1;

    [Column(TypeName = "decimal(18,4)")]
    public decimal PricePerUnit { get; set; }

    [Column(TypeName = "decimal(5,2)")]
    public decimal VatRate { get; set; } = 20;

    public int SortOrder { get; set; } = 0;
}