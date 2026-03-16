using Microsoft.EntityFrameworkCore;
using SaasDashboard.Api.Data;
using SaasDashboard.Api.Models.DTOs;
using SaasDashboard.Api.Models.Entities;

namespace SaasDashboard.Api.Services;

public interface IDashboardService
{
    Task<PlatformOverviewDto> GetPlatformOverviewAsync();
    Task<RegionalStatsDto> GetRegionalStatsAsync(string region);
    Task<ClerkDashboardDto> GetClerkDashboardAsync(Guid storeId);
    Task<List<StoreListDto>> GetAccessibleStoresAsync();
}

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _db;
    private readonly ICurrentTenantService _tenant;

    public DashboardService(AppDbContext db, ICurrentTenantService tenant)
    {
        _db = db;
        _tenant = tenant;
    }

    // ── SystemAdmin only ─────────────────────────────────────────────────
    public async Task<PlatformOverviewDto> GetPlatformOverviewAsync()
    {
        var tenants = await _db.Tenants.IgnoreQueryFilters().Where(t => t.IsActive).ToListAsync();
        var totalUsers = await _db.Users.CountAsync();
        var totalStores = await _db.Stores.IgnoreQueryFilters().CountAsync(s => s.IsActive);
        var totalRevenue = await _db.SalesRecords.IgnoreQueryFilters().SumAsync(r => r.Amount);

        // Revenue last 30 days vs previous 30 days for growth %
        var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);
        var sixtyDaysAgo = DateTime.UtcNow.AddDays(-60);
        var recentRevenue = await _db.SalesRecords.IgnoreQueryFilters()
            .Where(r => r.SaleDate >= thirtyDaysAgo).SumAsync(r => r.Amount);
        var priorRevenue = await _db.SalesRecords.IgnoreQueryFilters()
            .Where(r => r.SaleDate >= sixtyDaysAgo && r.SaleDate < thirtyDaysAgo).SumAsync(r => r.Amount);
        var growth = priorRevenue == 0 ? 0 : Math.Round((recentRevenue - priorRevenue) / priorRevenue * 100, 2);

        // Top tenants by revenue
        var topTenants = await _db.Stores.IgnoreQueryFilters()
            .GroupBy(s => new { s.TenantId })
            .Select(g => new
            {
                g.Key.TenantId,
                Revenue = g.SelectMany(s => s.SalesRecords).Sum(r => r.Amount),
                StoreCount = g.Count()
            })
            .OrderByDescending(x => x.Revenue)
            .Take(5)
            .ToListAsync();

        var topTenantDtos = topTenants.Select(t =>
        {
            var ten = tenants.FirstOrDefault(x => x.Id == t.TenantId);
            return new TenantSummaryDto(
                t.TenantId.ToString(), ten?.Name ?? "Unknown",
                t.StoreCount, 0, t.Revenue);
        }).ToList();

        // Daily revenue trend (last 14 days)
        var trend = await GetDailyTrendAsync(DateTime.UtcNow.AddDays(-14), ignoreFilters: true);

        return new PlatformOverviewDto(tenants.Count, totalUsers, totalStores,
            totalRevenue, growth, topTenantDtos, trend);
    }

    // ── RegionalManager ───────────────────────────────────────────────────
    public async Task<RegionalStatsDto> GetRegionalStatsAsync(string region)
    {
        var stores = await _db.Stores
            .Where(s => s.IsActive && (string.IsNullOrEmpty(region) || s.Region == region))
            .Include(s => s.SalesRecords)
            .ToListAsync();

        var totalRevenue = stores.SelectMany(s => s.SalesRecords).Sum(r => r.Amount);

        var rankings = stores.Select(s => new StoreRankingDto(
            s.Id.ToString(), s.Name, s.Region,
            s.SalesRecords.Sum(r => r.Amount),
            s.SalesRecords.Count,
            s.SalesRecords.Count == 0 ? 0 : Math.Round(s.SalesRecords.Sum(r => r.Amount) / s.SalesRecords.Count, 2)
        )).OrderByDescending(r => r.TotalRevenue).ToList();

        var trend = await GetDailyTrendAsync(DateTime.UtcNow.AddDays(-14));

        return new RegionalStatsDto(region, stores.Count, totalRevenue, 0, rankings, trend);
    }

    // ── StoreClerk ────────────────────────────────────────────────────────
    public async Task<ClerkDashboardDto> GetClerkDashboardAsync(Guid storeId)
    {
        var store = await _db.Stores.Include(s => s.SalesRecords)
            .FirstOrDefaultAsync(s => s.Id == storeId);

        if (store == null)
            return new ClerkDashboardDto("Unknown", "", 0, 0, 0, 0,
                new List<DailyRevenueDto>(), new List<TopProductDto>());

        var today = DateTime.UtcNow.Date;
        var weekAgo = today.AddDays(-7);
        var monthAgo = today.AddDays(-30);

        var todayRecords = store.SalesRecords.Where(r => r.SaleDate.Date == today).ToList();
        var weekRecords = store.SalesRecords.Where(r => r.SaleDate >= weekAgo).ToList();
        var monthRecords = store.SalesRecords.Where(r => r.SaleDate >= monthAgo).ToList();

        var last7Days = Enumerable.Range(0, 7)
            .Select(i => today.AddDays(-i))
            .Select(d => new DailyRevenueDto(
                d.ToString("yyyy-MM-dd"),
                store.SalesRecords.Where(r => r.SaleDate.Date == d).Sum(r => r.Amount),
                store.SalesRecords.Count(r => r.SaleDate.Date == d)
            ))
            .Reverse()
            .ToList();

        var topProducts = store.SalesRecords
            .GroupBy(r => new { r.ProductName, r.Category })
            .Select(g => new TopProductDto(g.Key.ProductName, g.Key.Category,
                g.Sum(r => r.Quantity), g.Sum(r => r.Amount)))
            .OrderByDescending(p => p.Revenue)
            .Take(5)
            .ToList();

        return new ClerkDashboardDto(
            store.Name, store.Region,
            todayRecords.Sum(r => r.Amount), todayRecords.Count,
            weekRecords.Sum(r => r.Amount), monthRecords.Sum(r => r.Amount),
            last7Days, topProducts
        );
    }

    public async Task<List<StoreListDto>> GetAccessibleStoresAsync()
    {
        var query = _db.Stores.Where(s => s.IsActive);
        if (_tenant.UserRole == "RegionalManager" && !string.IsNullOrEmpty(_tenant.UserRegion))
            query = query.Where(s => s.Region == _tenant.UserRegion);

        return await query
            .Select(s => new StoreListDto(s.Id.ToString(), s.Name, s.Region))
            .ToListAsync();
    }

    // ── Helpers ────────────────────────────────────────────────────────────
    private async Task<List<DailyRevenueDto>> GetDailyTrendAsync(DateTime from, bool ignoreFilters = false)
    {
        var query = ignoreFilters
            ? _db.SalesRecords.IgnoreQueryFilters().Where(r => r.SaleDate >= from)
            : _db.SalesRecords.Where(r => r.SaleDate >= from);

        var raw = await query
            .GroupBy(r => r.SaleDate.Date)
            .Select(g => new { Date = g.Key, Revenue = g.Sum(r => r.Amount), Count = g.Count() })
            .OrderBy(x => x.Date)
            .ToListAsync();

        return raw.Select(x => new DailyRevenueDto(
            x.Date.ToString("yyyy-MM-dd"), x.Revenue, x.Count)).ToList();
    }
}

