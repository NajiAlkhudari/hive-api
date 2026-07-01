namespace Book.Common.Dtos;

public class ServiceAvailabilityDto
{
    public Guid Id { get; set; }
    public Guid ServiceId { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
}
