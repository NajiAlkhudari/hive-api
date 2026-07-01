using Book.DB.Tenancy;
using Microsoft.AspNetCore.Http;

namespace Book.Service.Services;

public class CurrentTenantService : ICurrentTenantService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentTenantService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid? TenantId
    {
        get
        {
            var tenantValue = _httpContextAccessor.HttpContext?.Items[TenantConstants.TenantIdItemKey];

            if (tenantValue is Guid tenantId)
            {
                return tenantId;
            }

            if (tenantValue is string tenantIdString && Guid.TryParse(tenantIdString, out tenantId))
            {
                return tenantId;
            }

            return null;
        }
    }

    public string? TenantSlug =>
        _httpContextAccessor.HttpContext?.Items[TenantConstants.TenantSlugItemKey]?.ToString();

    public bool HasTenant => TenantId.HasValue;
}
