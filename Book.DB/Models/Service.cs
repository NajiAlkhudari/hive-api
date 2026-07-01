using Book.DB.Enums;
using Book.DB.Tenancy;

namespace Book.DB.Models;

public class Service : ITenantScopedEntity
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Info { get; set; }
    public decimal Price { get; set; }
    public int durationInMinutes { get; set; }
    public ServiceStatus ServiceStatus { get; set; }
    public Guid? UserId { get; set; }
    public User? User { get; set; }
    public Guid VendorProfileId { get; set; }
    public virtual VendorProfile VendorProfile { get; set; }
    public virtual ICollection<ServiceAvailability> ServiceAvailabilities { get; set; }
    public virtual ICollection<Rating> Ratings { get; set; }
    public virtual ICollection<Boook> Bookings { get; set; } = new List<Boook>();
    public string? ImagePath { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
