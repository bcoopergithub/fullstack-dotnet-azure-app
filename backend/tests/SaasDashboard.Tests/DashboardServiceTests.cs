using Microsoft.EntityFrameworkCore;
using SaasDashboard.Api.Data;
using SaasDashboard.Api.Models.Entities;
using SaasDashboard.Api.Services;
using Xunit;

namespace SaasDashboard.Tests;

public class DashboardServiceTests
{
    private static (AppDbContext db, CurrentTenantService tenantService) CreateContext(
        string role = "SystemAdmin", Guid? tenantId = null, string region = "")
    {
        var tenantService = new CurrentTenantService();
        var tid = tenantId ?? Guid.Empty;
        tenantService.SetTenant(tid, "test-user", role, region);

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var db = new AppDbContext(options, tenantService);
        return (db, tenantService);
    }

    [Fact]
    public async Task GetClerkDashboardAsync_NonExistentStore_ReturnsEmptyDto()
    {
        // Arrange
        var (db, tenantService) = CreateContext();
        var service = new DashboardService(db, tenantService);

        // Act
        var result = await service.GetClerkDashboardAsync(Guid.NewGuid());

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Unknown", result.StoreName);
        Assert.Equal(0, result.TodayRevenue);
    }

    [Fact]
    public async Task GetClerkDashboardAsync_ExistingStore_ReturnsSalesData()
    {
        // Arrange
        var (db, tenantService) = CreateContext();

        var tenant = new Tenant { Id = Guid.NewGuid(), Name = "TestCorp", Slug = "testcorp" };
        db.Tenants.Add(tenant);

        var store = new Store
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            Name = "Test Store",
            Region = "NSW"
        };
        db.Stores.Add(store);

        db.SalesRecords.AddRange(
            new SalesRecord { StoreId = store.Id, Amount = 100, Quantity = 1, SaleDate = DateTime.UtcNow, ProductName = "Widget", Category = "Tools" },
            new SalesRecord { StoreId = store.Id, Amount = 200, Quantity = 2, SaleDate = DateTime.UtcNow, ProductName = "Gadget", Category = "Electronics" }
        );

        await db.SaveChangesAsync();

        var service = new DashboardService(db, tenantService);

        // Act
        var result = await service.GetClerkDashboardAsync(store.Id);

        // Assert
        Assert.Equal("Test Store", result.StoreName);
        Assert.Equal(300, result.TodayRevenue);
        Assert.Equal(2, result.TodayTransactions);
        Assert.Equal(2, result.TopProducts.Count);
    }

    [Fact]
    public async Task GetAccessibleStores_RegionalManager_OnlySeesOwnRegion()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var (db, tenantService) = CreateContext("RegionalManager", tenantId, "NSW");

        var tenant = new Tenant { Id = tenantId, Name = "TestCorp", Slug = "testcorp" };
        db.Tenants.Add(tenant);

        db.Stores.AddRange(
            new Store { TenantId = tenantId, Name = "NSW Store",  Region = "NSW" },
            new Store { TenantId = tenantId, Name = "VIC Store",  Region = "VIC" }
        );
        await db.SaveChangesAsync();

        var service = new DashboardService(db, tenantService);

        // Act
        var stores = await service.GetAccessibleStoresAsync();

        // Assert — manager should only see NSW store
        Assert.Single(stores);
        Assert.Equal("NSW Store", stores[0].StoreName);
    }

    [Fact]
    public async Task GetAccessibleStores_SystemAdmin_SeesAllStores()
    {
        // Arrange
        var (db, tenantService) = CreateContext("SystemAdmin");

        var t1 = new Tenant { Id = Guid.NewGuid(), Name = "Corp A", Slug = "corpa" };
        var t2 = new Tenant { Id = Guid.NewGuid(), Name = "Corp B", Slug = "corpb" };
        db.Tenants.AddRange(t1, t2);

        db.Stores.AddRange(
            new Store { TenantId = t1.Id, Name = "Store A1", Region = "NSW" },
            new Store { TenantId = t1.Id, Name = "Store A2", Region = "VIC" },
            new Store { TenantId = t2.Id, Name = "Store B1", Region = "Singapore" }
        );
        await db.SaveChangesAsync();

        var service = new DashboardService(db, tenantService);

        // Act
        var stores = await service.GetAccessibleStoresAsync();

        // Assert — admin sees all 3 stores
        Assert.Equal(3, stores.Count);
    }
}

