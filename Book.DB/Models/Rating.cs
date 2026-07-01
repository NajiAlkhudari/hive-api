using Book.DB.Tenancy;

namespace Book.DB.Models;

public class Rating : ITenantScopedEntity
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid VendorProfileId { get; set; }
    public virtual VendorProfile VendorProfile { get; set; }
    public Guid ClientId { get; set; }
    public virtual Client Client { get; set; }
    public Guid ServiceId { get; set; }
    public virtual Service Service { get; set; }
    public int RatingValue { get; set; }
    public string Comment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
