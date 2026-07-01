using Book.DB.Enums;
using Book.DB.Tenancy;

namespace Book.DB.Models;

public class Boook : ITenantScopedEntity
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid ServiceId { get; set; }
    public virtual Service Service { get; set; }
    public Guid ClientId { get; set; }
    public virtual Client Client { get; set; }
    public DateTime BookingDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public BookingStatus Status { get; set; }
}
