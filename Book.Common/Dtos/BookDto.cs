using Book.DB.Enums;

namespace Book.Common.Dtos;

public class BookDto
{
    public Guid Id { get; set; }
    public Guid ServiceId { get; set; }
    public Guid ClientId { get; set; }
    public DateTime BookingDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public DateTime CreatedAt { get; set; }
    public BookingStatus Status { get; set; }
}
