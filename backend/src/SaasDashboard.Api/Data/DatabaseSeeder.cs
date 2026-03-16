using Microsoft.AspNetCore.Identity;
using SaasDashboard.Api.Models.Entities;

namespace SaasDashboard.Api.Data;

/// <summary>
/// Seeds demo tenants, users, stores and sales records on first run.
/// </summary>
public static class DatabaseSeeder
{
    public static async Task SeedAsync(AppDbContext db, UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        // ── Roles ────────────────────────────────────────────────────────
        string[] roles = ["SystemAdmin", "RegionalManager", "StoreClerk"];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        if (db.Tenants.IgnoreQueryFilters().Any()) return; // already seeded

        // ── Tenants ──────────────────────────────────────────────────────
        var techCorp = new Tenant { Id = Guid.NewGuid(), Name = "TechCorp Australia", Slug = "techcorp" };
        var retailGroup = new Tenant { Id = Guid.NewGuid(), Name = "RetailGroup Asia", Slug = "retailgroup" };
        db.Tenants.AddRange(techCorp, retailGroup);
        await db.SaveChangesAsync();

        // ── Stores ───────────────────────────────────────────────────────
        var stores = new List<Store>
        {
            new() { TenantId = techCorp.Id, Name = "TechCorp Sydney CBD",   Region = "NSW", ManagerUserId = "" },
            new() { TenantId = techCorp.Id, Name = "TechCorp Melbourne",    Region = "VIC", ManagerUserId = "" },
            new() { TenantId = techCorp.Id, Name = "TechCorp Brisbane",     Region = "QLD", ManagerUserId = "" },
            new() { TenantId = retailGroup.Id, Name = "RetailGroup SG",     Region = "Singapore", ManagerUserId = "" },
            new() { TenantId = retailGroup.Id, Name = "RetailGroup KL",     Region = "Malaysia",  ManagerUserId = "" },
        };
        db.Stores.AddRange(stores);
        await db.SaveChangesAsync();

        // ── Users ─────────────────────────────────────────────────────────
        async Task<AppUser> CreateUser(string email, string name, Guid tenantId, string region, string role)
        {
            var user = new AppUser
            {
                UserName = email, Email = email, FullName = name,
                TenantId = tenantId, Region = region, EmailConfirmed = true
            };
            await userManager.CreateAsync(user, "Password123!");
            await userManager.AddToRoleAsync(user, role);
            return user;
        }

        // SystemAdmin (cross-tenant god account)
        await CreateUser("admin@saas.dev", "Platform Admin", techCorp.Id, "", "SystemAdmin");

        // TechCorp team
        var tcManager = await CreateUser("manager.nsw@techcorp.com", "Alice Chen",    techCorp.Id,    "NSW", "RegionalManager");
        await CreateUser("clerk1@techcorp.com",    "Bob Wang",      techCorp.Id,    "NSW", "StoreClerk");
        await CreateUser("clerk2@techcorp.com",    "Carol Li",      techCorp.Id,    "VIC", "StoreClerk");

        // RetailGroup team
        await CreateUser("manager@retailgroup.com", "David Tan",   retailGroup.Id, "Singapore", "RegionalManager");
        await CreateUser("clerk@retailgroup.com",   "Eve Lim",     retailGroup.Id, "Singapore", "StoreClerk");

        // ── Sales Records (random demo data) ────────────────────────────
        var rng = new Random(42);
        var products = new[] {
            ("MacBook Pro", "Electronics", 2499m),
            ("iPhone 15",  "Electronics", 1199m),
            ("AirPods Pro","Electronics",  299m),
            ("Office Chair","Furniture",   499m),
            ("Standing Desk","Furniture",  799m),
        };

        var records = new List<SalesRecord>();
        foreach (var store in stores)
        {
            for (int i = 0; i < 60; i++)
            {
                var (product, category, basePrice) = products[rng.Next(products.Length)];
                var qty = rng.Next(1, 5);
                records.Add(new SalesRecord
                {
                    StoreId = store.Id,
                    ProductName = product,
                    Category = category,
                    Amount = basePrice * qty * (decimal)(0.9 + rng.NextDouble() * 0.2),
                    Quantity = qty,
                    SaleDate = DateTime.UtcNow.AddDays(-rng.Next(0, 60)),
                    CashierId = ""
                });
            }
        }
        db.SalesRecords.AddRange(records);
        await db.SaveChangesAsync();
    }
}

