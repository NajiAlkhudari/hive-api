using System.ComponentModel.DataAnnotations;
using Book.DB.Enums;

namespace Book.Common.Dtos;

public class CreateUpdateBookDto
{
    [Required]
    public Guid ServiceId { get; set; }

    [Required]
    public DateTime BookingDate { get; set; }

    [Required]
    public TimeSpan StartTime { get; set; }

    [Required]
    public TimeSpan EndTime { get; set; }

    [Required]
    [Phone] // التحقق من رقم الهاتف
    public string ClientPhoneNumber { get; set; }

    public string ClientName { get; set; } = "Guest";

    public BookingStatus Status { get; set; } = BookingStatus.Pending;
}
