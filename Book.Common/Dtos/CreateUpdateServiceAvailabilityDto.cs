using System.ComponentModel.DataAnnotations;

namespace Book.Common.Dtos;

public class CreateUpdateServiceAvailabilityDto
{
    [Required]
    public Guid ServiceId { get; set; }

    [Required]
    public DayOfWeek DayOfWeek { get; set; }

    [Required]
    public TimeSpan StartTime { get; set; }

    [Required]
    public TimeSpan EndTime { get; set; }
}
