using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaasDashboard.Api.Data;
using SaasDashboard.Api.Models.Entities;
using SaasDashboard.Api.Services;

namespace SaasDashboard.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "SystemAdmin,RegionalManager")]
public class UsersController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly AppDbContext _db;
    private readonly ICurrentTenantService _tenant;

    public UsersController(UserManager<AppUser> userManager, AppDbContext db, ICurrentTenantService tenant)
    {
        _userManager = userManager;
        _db = db;
        _tenant = tenant;
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        // SystemAdmin sees all; RegionalManager sees their tenant only (via scoped context)
        var query = _db.Users.AsQueryable();

        if (_tenant.UserRole != "SystemAdmin" && _tenant.TenantId.HasValue)
            query = query.Where(u => u.TenantId == _tenant.TenantId.Value);

        var users = await query
            .Select(u => new
            {
                u.Id, u.FullName, u.Email, u.Region,
                u.TenantId, u.IsActive, u.CreatedAt
            })
            .OrderBy(u => u.FullName)
            .ToListAsync();

        return Ok(users);
    }

    [HttpPatch("{userId}/deactivate")]
    [Authorize(Roles = "SystemAdmin")]
    public async Task<IActionResult> DeactivateUser(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        user.IsActive = false;
        await _userManager.UpdateAsync(user);
        return Ok(new { message = "User deactivated." });
    }
}

