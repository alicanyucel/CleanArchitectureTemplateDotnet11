using CleanArchitecture.Application.Abstractions.MultiTenancy;
using Microsoft.AspNetCore.Http;

namespace CleanArchitecture.Infrastructure.MultiTenancy;

internal sealed class TenantService(IHttpContextAccessor httpContextAccessor) : ITenantService
{
    public string? GetCurrentTenantId()
        => httpContextAccessor.HttpContext?.Request.Headers["X-Tenant-Id"].FirstOrDefault();
}
