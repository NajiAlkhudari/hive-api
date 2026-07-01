namespace Book.DB.Tenancy;

public interface ICurrentTenantService
{
    Guid? TenantId { get; }
    string? TenantSlug { get; }
    bool HasTenant { get; }
}
