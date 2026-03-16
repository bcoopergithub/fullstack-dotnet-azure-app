using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaasDashboard.Api.Services;

namespace SaasDashboard.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;
    private readonly ICurrentTenantService _tenant;

    public DashboardController(IDashboardService dashboardService, ICurrentTenantService tenant)
    {
        _dashboardService = dashboardService;
        _tenant = tenant;
    }

    /// <summary>Platform-wide overview — SystemAdmin only.</summary>
    [HttpGet("platform-overview")]
    [Authorize(Roles = "SystemAdmin")]
    public async Task<IActionResult> GetPlatformOverview()
    {
        var data = await _dashboardService.GetPlatformOverviewAsync();
        return Ok(data);
    }

    /// <summary>Regional stats — SystemAdmin or RegionalManager.</summary>
    [HttpGet("regional-stats")]
    [Authorize(Roles = "SystemAdmin,RegionalManager")]
    public async Task<IActionResult> GetRegionalStats([FromQuery] string? region)
    {
        // Managers are locked to their own region; Admins can specify any
        var effectiveRegion = _tenant.UserRole == "RegionalManager"
            ? _tenant.UserRegion ?? string.Empty
            : region ?? string.Empty;

        var data = await _dashboardService.GetRegionalStatsAsync(effectiveRegion);
        return Ok(data);
    }

    /// <summary>Store-level dashboard — all authenticated roles.
    /// StoreClerk may only query their own store (enforced by query filter).</summary>
    [HttpGet("store/{storeId}")]
    public async Task<IActionResult> GetStoreDashboard(Guid storeId)
    {
        var data = await _dashboardService.GetClerkDashboardAsync(storeId);
        return Ok(data);
    }

    /// <summary>Returns all stores the calling user can access.</summary>
    [HttpGet("stores")]
    public async Task<IActionResult> GetAccessibleStores()
    {
        var stores = await _dashboardService.GetAccessibleStoresAsync();
        return Ok(stores);
    }
}

