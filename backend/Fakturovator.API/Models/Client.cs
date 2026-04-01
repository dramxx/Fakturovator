using System.ComponentModel.DataAnnotations;

namespace Fakturovator.API.Models;

public class Client
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string BusinessName { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Street { get; set; }

    [MaxLength(100)]
    public string? City { get; set; }

    [MaxLength(20)]
    public string? ZIP { get; set; }

    [MaxLength(100)]
    public string? State { get; set; }

    [MaxLength(20)]
    public string? CompanyIdICO { get; set; }

    [MaxLength(20)]
    public string? TaxNumberDIC { get; set; }

    [MaxLength(20)]
    public string? VatIdICDPH { get; set; }

    [MaxLength(100)]
    public string? Email { get; set; }

    public string? Details { get; set; }

    [MaxLength(200)]
    public string? DeliveryBusinessName { get; set; }

    [MaxLength(200)]
    public string? DeliveryStreet { get; set; }

    [MaxLength(100)]
    public string? DeliveryCity { get; set; }

    [MaxLength(20)]
    public string? DeliveryZIP { get; set; }

    [MaxLength(100)]
    public string? DeliveryState { get; set; }

    public decimal TotalDiscountPercent { get; set; } = 0;

    public int DueDateDays { get; set; } = 15;

    [MaxLength(50)]
    public string? DefaultPriceLevel { get; set; }

    [MaxLength(50)]
    public string? DefaultPaymentMethod { get; set; }

    [MaxLength(10)]
    public string? DefaultLanguage { get; set; }

    [MaxLength(10)]
    public string? DefaultCurrency { get; set; } = "EUR";

    public string? NoteAboveItems { get; set; }

    public string? NoteBelowItems { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public int UserId { get; set; }
}