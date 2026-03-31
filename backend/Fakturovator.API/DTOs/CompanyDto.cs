using System.ComponentModel.DataAnnotations;

namespace Fakturovator.API.DTOs;

public class CreateCompanyRequest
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

    public bool VatPayer { get; set; }

    [StringLength(30)]
    public string? Phone { get; set; }

    [EmailAddress]
    [StringLength(100)]
    public string? Email { get; set; }

    [StringLength(100)]
    public string? Website { get; set; }

    [StringLength(50)]
    public string? DefaultBankAccount { get; set; }

    public string? NoteAboveItems { get; set; }

    public string? NoteBelowItems { get; set; }

    [StringLength(100)]
    public string? IssuedBy { get; set; }

    public string? Details { get; set; }
}

public class UpdateCompanyRequest : CreateCompanyRequest { }

public class CompanyResponse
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
    public bool VatPayer { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    public string? DefaultBankAccount { get; set; }
    public string? NoteAboveItems { get; set; }
    public string? NoteBelowItems { get; set; }
    public string? IssuedBy { get; set; }
    public string? Details { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}