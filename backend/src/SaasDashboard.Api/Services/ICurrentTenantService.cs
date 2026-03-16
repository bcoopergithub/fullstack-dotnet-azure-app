namespace SaasDashboard.Api.Services;

public interface ICurrentTenantService
{
    Guid? TenantId { get; }
    string? UserId { get; }
    string? UserRole { get; }
    string? UserRegion { get; }
    void SetTenant(Guid tenantId, string userId, string role, string region);
}

