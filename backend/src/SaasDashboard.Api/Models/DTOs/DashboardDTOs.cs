namespace SaasDashboard.Api.Models.DTOs;

// ─── Admin Dashboard ────────────────────────────────────────────────────
public record PlatformOverviewDto(
    int TotalTenants,
    int TotalUsers,
    int TotalStores,
    decimal TotalRevenue,
    decimal RevenueGrowthPercent,
    List<TenantSummaryDto> TopTenants,
    List<DailyRevenueDto> RevenueTrend
);

public record TenantSummaryDto(
    string TenantId,
    string TenantName,
    int StoreCount,
    int UserCount,
    decimal TotalRevenue
);

// ─── Regional Manager Dashboard ─────────────────────────────────────────
public record RegionalStatsDto(
    string Region,
    int StoreCount,
    decimal TotalRevenue,
    decimal RevenueGrowthPercent,
    List<StoreRankingDto> StoreRankings,
    List<DailyRevenueDto> RevenueTrend
);

public record StoreRankingDto(
    string StoreId,
    string StoreName,
    string Region,
    decimal TotalRevenue,
    int TotalTransactions,
    decimal AvgTransactionValue
);

// ─── Store Clerk Dashboard ───────────────────────────────────────────────
public record ClerkDashboardDto(
    string StoreName,
    string Region,
    decimal TodayRevenue,
    int TodayTransactions,
    decimal WeekRevenue,
    decimal MonthRevenue,
    List<DailyRevenueDto> Last7DaysTrend,
    List<TopProductDto> TopProducts
);

// ─── Shared ────────────────────────────────────────────────────────────
public record DailyRevenueDto(
    string Date,
    decimal Revenue,
    int Transactions
);

public record TopProductDto(
    string ProductName,
    string Category,
    int QuantitySold,
    decimal Revenue
);

public record StoreListDto(
    string StoreId,
    string StoreName,
    string Region
);

