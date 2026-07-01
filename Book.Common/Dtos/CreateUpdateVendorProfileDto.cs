using System.ComponentModel.DataAnnotations;

namespace Book.Common.Dtos;

public class CreateUpdateVendorProfileDto
{
    [Required]
    public Guid UserId { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public required string ShopeName { get; set; }

    [Required]
    [StringLength(200, MinimumLength = 5)]
    public required string Address { get; set; }

    [StringLength(200)]
    public string? AddressTwo { get; set; }

    [Required]
    [StringLength(1000, MinimumLength = 10)]
    public required string Description { get; set; }

    [StringLength(500)]
    public string? Info { get; set; }

    public bool IsActive { get; set; } = true;

    public string? ProfileImagePath { get; set; }
}
