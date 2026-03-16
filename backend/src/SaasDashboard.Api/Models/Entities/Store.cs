namespace SaasDashboard.Api.Models.Entities;

public class Store
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public string ManagerUserId { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<SalesRecord> SalesRecords { get; set; } = new List<SalesRecord>();
}

