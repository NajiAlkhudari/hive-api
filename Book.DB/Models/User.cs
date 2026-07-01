using Book.DB.Enums;
using Book.DB.Tenancy;

namespace Book.DB.Models;


public class User : ITenantScopedEntity
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid? ClientId { get; set; }
    public string? Email { get; set; }
    public string Phone { get; set; }
    public string PasswordHash { get; set; }
    public string FullName { get; set; }
    public UserRole Role { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public virtual Client? Client { get; set; }
    public VendorProfile? VendorProfile { get; set; }
    public virtual ICollection<Service> ApprovedServices { get; set; } = new List<Service>();
    public string? ProfileImagePath { get; set; }
}
