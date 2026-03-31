using System.ComponentModel.DataAnnotations;

namespace Fakturovator.API.DTOs;

public class CreateClientRequest
{
    [Required]
    [StringLength(200)]
    public string BusinessName { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Street { get; set; }

    [StringLength(100)]
    public string? City { get; set; }

    [StringLength(20)]
    public string? ZIP { get; set; }

    [StringLength(100)]
    public string? State { get; set; }

    [StringLength(20)]
    public string? CompanyIdICO { get; set; }

    [StringLength(20)]
    public string? TaxNumberDIC { get; set; }

    [StringLength(20)]
    public string? VatIdICDPH { get; set; }

    [EmailAddress]
    [StringLength(100)]
    public string? Email { get; set; }

    public string? Details { get; set; }

    [StringLength(200)]
    public string? DeliveryBusinessName { get; set; }

    [StringLength(200)]
    public string? DeliveryStreet { get; set; }

    [StringLength(100)]
    public string? DeliveryCity { get; set; }

    [StringLength(20)]
    public string? DeliveryZIP { get; set; }

    [StringLength(100)]
    public string? DeliveryState { get; set; }

    [Range(0, 100)]
    public decimal TotalDiscountPercent { get; set; }

    [Range(0, 365)]
    public int DueDateDays { get; set; }

    [StringLength(50)]
    public string? DefaultPriceLevel { get; set; }

    [StringLength(50)]
    public string? DefaultPaymentMethod { get; set; }

    [StringLength(10)]
    public string? DefaultLanguage { get; set; }

    [StringLength(10)]
    public string? DefaultCurrency { get; set; }

    public string? NoteAboveItems { get; set; }

    public string? NoteBelowItems { get; set; }
}

public class UpdateClientRequest : CreateClientRequest { }

public class ClientResponse
{
    public int Id { get; set; }
    public string BusinessName { get; set; } = string.Empty;
    public string? Street { get; set; }
    public string? City { get; set; }
    public string? ZIP { get; set; }
    public string? State { get; set; }
    public string? CompanyIdICO { get; set; }
    public string? TaxNumberDIC { get; set; }
    public string? VatIdICDPH { get; set; }
    public string? Email { get; set; }
    public string? Details { get; set; }
    public string? DeliveryBusinessName { get; set; }
    public string? DeliveryStreet { get; set; }
    public string? DeliveryCity { get; set; }
    public string? DeliveryZIP { get; set; }
    public string? DeliveryState { get; set; }
    public decimal TotalDiscountPercent { get; set; }
    public int DueDateDays { get; set; }
    public string? DefaultPriceLevel { get; set; }
    public string? DefaultPaymentMethod { get; set; }
    public string? DefaultLanguage { get; set; }
    public string? DefaultCurrency { get; set; }
    public string? NoteAboveItems { get; set; }
    public string? NoteBelowItems { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}