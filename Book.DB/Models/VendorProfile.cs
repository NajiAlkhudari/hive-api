using Book.DB.Tenancy;

namespace Book.DB.Models;

public class VendorProfile : ITenantScopedEntity
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid UserId { get; set; }
    public virtual User User { get; set; }
    public string ShopeName { get; set; }
    public string Address { get; set; }
    public string? AddressTwo { get; set; }
    public string Description { get; set; }
    public string? Info { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public virtual ICollection<Service> Services { get; set; } = new List<Service>();
    public virtual ICollection<BlockedSlots> BlockedSlots { get; set; } = new List<BlockedSlots>();
    public virtual ICollection<Rating> Ratings { get; set; } = new List<Rating>();
    public string? ProfileImagePath { get; set; }
}
