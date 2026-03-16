using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SaasDashboard.Api.Models.Entities;
using SaasDashboard.Api.Services;

namespace SaasDashboard.Api.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    private readonly ICurrentTenantService _tenantService;

    public AppDbContext(DbContextOptions<AppDbContext> options, ICurrentTenantService tenantService)
        : base(options)
    {
        _tenantService = tenantService;
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Store> Stores => Set<Store>();
    public DbSet<SalesRecord> SalesRecords => Set<SalesRecord>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // ─── Tenant ────────────────────────────────────────────────
        builder.Entity<Tenant>(e =>
        {
            e.HasKey(t => t.Id);
            e.HasIndex(t => t.Slug).IsUnique();
            e.Property(t => t.Name).IsRequired().HasMaxLength(200);
            e.Property(t => t.Slug).IsRequired().HasMaxLength(100);
        });

        // ─── AppUser ───────────────────────────────────────────────
        builder.Entity<AppUser>(e =>
        {
            e.Property(u => u.FullName).HasMaxLength(200);
            e.Property(u => u.Region).HasMaxLength(100);
            e.HasOne(u => u.Tenant)
             .WithMany(t => t.Users)
             .HasForeignKey(u => u.TenantId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ─── Store ─────────────────────────────────────────────────
        builder.Entity<Store>(e =>
        {
            e.HasKey(s => s.Id);
            e.Property(s => s.Name).IsRequired().HasMaxLength(200);
            e.Property(s => s.Region).HasMaxLength(100);
            e.HasOne(s => s.Tenant)
             .WithMany(t => t.Stores)
             .HasForeignKey(s => s.TenantId)
             .OnDelete(DeleteBehavior.Cascade);

            // Multi-tenant Global Query Filter – non-admin requests are automatically scoped
            e.HasQueryFilter(s =>
                _tenantService.UserRole == "SystemAdmin" ||
                s.TenantId == _tenantService.TenantId);
        });

        // ─── SalesRecord ────────────────────────────────────────────
        builder.Entity<SalesRecord>(e =>
        {
            e.HasKey(r => r.Id);
            e.Property(r => r.Amount).HasPrecision(18, 2);
            e.Property(r => r.ProductName).HasMaxLength(200);
            e.Property(r => r.Category).HasMaxLength(100);
            e.HasOne(r => r.Store)
             .WithMany(s => s.SalesRecords)
             .HasForeignKey(r => r.StoreId)
             .OnDelete(DeleteBehavior.Cascade);
        });
    }
}

