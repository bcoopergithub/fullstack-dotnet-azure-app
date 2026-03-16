using Microsoft.AspNetCore.Identity;

namespace SaasDashboard.Api.Models.Entities;

public class AppUser : IdentityUser
{
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; } = null!;
    public string FullName { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty; // for RegionalManager scope
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
}

