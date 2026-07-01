using Book.DB.Tenancy;

namespace Book.DB.Models;

public class ServiceAvailability : ITenantScopedEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public Guid ServiceId { get; set; }
    public Service Service { get; set; }
    // DayOfWeek enum (0=Sunday ... 6=Saturday) matches C# standard
    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
