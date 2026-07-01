using System.ComponentModel.DataAnnotations;
using Book.DB.Enums;
using Microsoft.AspNetCore.Http;

namespace Book.Common.Dtos;

public class CreateUpdateServiceDto
{
    [Required]
    [StringLength(200, MinimumLength = 3)]
    public required string Title { get; set; }

    [Required]
    [StringLength(1000, MinimumLength = 10)]
    public required string Description { get; set; }

    [StringLength(500)]
    public required string Info { get; set; }

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
    public decimal Price { get; set; }

    [Required]
    [Range(1, 1440, ErrorMessage = "Duration must be between 1 and 1440 minutes")]
    public int DurationInMinutes { get; set; }

    public ServiceStatus ServiceStatus { get; set; } = ServiceStatus.Pending;

    [Required]
    public Guid VendorProfileId { get; set; }

    public IFormFile? ImageFile { get; set; }
}
