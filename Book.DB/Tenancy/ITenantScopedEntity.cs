namespace Book.DB.Tenancy;

public interface ITenantScopedEntity
{
    Guid Id { get; set; }
    Guid TenantId { get; set; }
    DateTime CreatedAt { get; set; }
    DateTime UpdatedAt { get; set; }
}
