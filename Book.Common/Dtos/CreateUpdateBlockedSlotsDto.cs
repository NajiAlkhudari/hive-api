using System.ComponentModel.DataAnnotations;

namespace Book.Common.Dtos;

public class CreateUpdateBlockedSlotsDto
{
    [Required]
    public Guid VendorProfileId { get; set; }

    [Required]
    public DateTime StartDateTime { get; set; }

    [Required]
    public DateTime EndDateTime { get; set; }

    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Reason { get; set; }
}
