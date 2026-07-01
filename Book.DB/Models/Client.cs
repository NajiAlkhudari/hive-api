using Book.DB.Tenancy;

namespace Book.DB.Models;


public class Client : ITenantScopedEntity
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Name { get; set; }
    public string PhoneNumber { get; set; }
    public string? Info { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public virtual ICollection<Rating> Ratings { get; set; }
    public virtual ICollection<Boook> Bookings { get; set; } = new List<Boook>();
}
