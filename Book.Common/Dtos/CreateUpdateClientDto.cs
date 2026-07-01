using System.ComponentModel.DataAnnotations;

namespace Book.Common.Dtos;

public class CreateUpdateClientDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public required string Name { get; set; }

    [Required]
    [Phone]
    public required string PhoneNumber { get; set; }

    [StringLength(500)]
    public string? Info { get; set; }
}
