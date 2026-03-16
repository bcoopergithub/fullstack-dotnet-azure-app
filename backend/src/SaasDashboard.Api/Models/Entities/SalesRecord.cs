namespace SaasDashboard.Api.Models.Entities;

public class SalesRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid StoreId { get; set; }
    public Store Store { get; set; } = null!;
    public string ProductName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int Quantity { get; set; }
    public DateTime SaleDate { get; set; } = DateTime.UtcNow;
    public string CashierId { get; set; } = string.Empty; // AppUser.Id
}

