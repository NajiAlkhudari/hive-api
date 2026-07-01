using Book.DB;
using Book.DB.Models;
using Book.DB.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace Book.API.Middleware;

public class TenantResolverMiddleware
{
    private readonly RequestDelegate _next;

    public TenantResolverMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ApplicationDbContext dbContext)
    {
        if (ShouldBypass(context.Request.Path))
        {
            await _next(context);
            return;
        }

        var tenantSlug = ResolveTenantSlug(context.Request);
        if (string.IsNullOrWhiteSpace(tenantSlug))
        {
            await WriteTenantErrorAsync(
                context,
                StatusCodes.Status400BadRequest,
                "Tenant is required.",
                "Provide an X-Tenant header or use a tenant subdomain.");
            return;
        }

        tenantSlug = tenantSlug.Trim().ToLowerInvariant();

        var tenant = await dbContext.Tenants
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Slug == tenantSlug);

        if (tenant is null)
        {
            await WriteTenantErrorAsync(
                context,
                StatusCodes.Status404NotFound,
                "Tenant was not found.",
                $"No active tenant matches slug '{tenantSlug}'.");
            return;
        }

        if (!tenant.IsActive)
        {
            await WriteTenantErrorAsync(
                context,
                StatusCodes.Status403Forbidden,
                "Tenant is inactive.",
                $"Tenant '{tenantSlug}' is currently inactive.");
            return;
        }

        context.Items[TenantConstants.TenantIdItemKey] = tenant.Id;
        context.Items[TenantConstants.TenantSlugItemKey] = tenant.Slug;

        if (context.User.Identity?.IsAuthenticated == true &&
            !TryValidateAuthenticatedTenantContext(context, tenant, out var validationError))
        {
            await WriteTenantErrorAsync(
                context,
                StatusCodes.Status403Forbidden,
                "Tenant mismatch.",
                validationError ?? "Authenticated tenant claims do not match the current request tenant.");
            return;
        }

        await _next(context);
    }

    private static bool ShouldBypass(PathString path)
    {
        return path.StartsWithSegments("/swagger")
            || path.StartsWithSegments("/favicon.ico")
            || path.StartsWithSegments("/health")
            || path.StartsWithSegments("/uploads");
    }

    private static string? ResolveTenantSlug(HttpRequest request)
    {
        if (request.Headers.TryGetValue(TenantConstants.TenantHeaderName, out var headerValues))
        {
            var headerSlug = headerValues.FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(headerSlug))
            {
                return headerSlug;
            }
        }

        var host = request.Host.Host;
        if (string.IsNullOrWhiteSpace(host) || host.Equals("localhost", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        if (System.Net.IPAddress.TryParse(host, out _))
        {
            return null;
        }

        var segments = host.Split('.', StringSplitOptions.RemoveEmptyEntries);
        return segments.Length >= 3 ? segments[0] : null;
    }

    private static bool TryValidateAuthenticatedTenantContext(HttpContext context, Tenant tenant, out string? validationError)
    {
        validationError = null;

        var tenantIdClaim = context.User.FindFirst("tenant_id")?.Value;
        var tenantSlugClaim = context.User.FindFirst("tenant_slug")?.Value;

        if (string.IsNullOrWhiteSpace(tenantIdClaim) && string.IsNullOrWhiteSpace(tenantSlugClaim))
        {
            validationError = "Authenticated token is missing tenant claims.";
            return false;
        }

        if (!string.IsNullOrWhiteSpace(tenantIdClaim) &&
            (!Guid.TryParse(tenantIdClaim, out var claimTenantId) || claimTenantId != tenant.Id))
        {
            validationError = "Authenticated token tenant_id does not match the current tenant.";
            return false;
        }

        if (!string.IsNullOrWhiteSpace(tenantSlugClaim) &&
            !string.Equals(tenantSlugClaim, tenant.Slug, StringComparison.OrdinalIgnoreCase))
        {
            validationError = "Authenticated token tenant_slug does not match the current tenant.";
            return false;
        }

        return true;
    }

    private static async Task WriteTenantErrorAsync(HttpContext context, int statusCode, string error, string detail)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsJsonAsync(new
        {
            error,
            detail,
            statusCode
        });
    }
}
