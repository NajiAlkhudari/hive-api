using System.ComponentModel.DataAnnotations;

namespace Book.Common.Dtos;

public class CreateUpdateRatingDto
{
    [Required]
    public Guid VendorProfileId { get; set; }

    [Required]
    public Guid ClientId { get; set; }

    [Required]
    public Guid ServiceId { get; set; }

    [Required]
    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
    public int RatingValue { get; set; }

    [Required]
    [StringLength(500, MinimumLength = 3)]
    public required string Comment { get; set; }
}
