namespace SaasDashboard.Api.Services;

public class CurrentTenantService : ICurrentTenantService
{
    public Guid? TenantId { get; private set; }
    public string? UserId { get; private set; }
    public string? UserRole { get; private set; }
    public string? UserRegion { get; private set; }

    public void SetTenant(Guid tenantId, string userId, string role, string region)
    {
        TenantId = tenantId;
        UserId = userId;
        UserRole = role;
        UserRegion = region;
    }
}

