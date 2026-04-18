namespace CleanArchitecture.Application.Abstractions.MultiTenancy;

public interface ITenantService
{
    string? GetCurrentTenantId();
}
