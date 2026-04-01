using System.ComponentModel.DataAnnotations;

namespace Fakturovator.API.Models;

public class Company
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

    public bool VatPayer { get; set; } = false;

    [MaxLength(30)]
    public string? Phone { get; set; }

    [MaxLength(100)]
    public string? Email { get; set; }

    [MaxLength(100)]
    public string? Website { get; set; }

    [MaxLength(50)]
    public string? DefaultBankAccount { get; set; }

    public string? NoteAboveItems { get; set; }

    public string? NoteBelowItems { get; set; }

    [MaxLength(100)]
    public string? IssuedBy { get; set; }

    public string? Details { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public int UserId { get; set; }
}
