using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SaasDashboard.Api.Data;
using SaasDashboard.Api.Models.DTOs;
using SaasDashboard.Api.Models.Entities;

namespace SaasDashboard.Api.Services;

public interface IAuthService
{
    Task<AuthResponse?> RegisterAsync(RegisterRequest request);
    Task<AuthResponse?> LoginAsync(LoginRequest request);
    Task<AuthResponse?> RefreshTokenAsync(string refreshToken);
}

public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public AuthService(UserManager<AppUser> userManager, AppDbContext db, IConfiguration config)
    {
        _userManager = userManager;
        _db = db;
        _config = config;
    }

    public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
    {
        // Resolve tenant by slug (ignore query filters for tenant lookup)
        var tenant = await _db.Tenants
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => t.Slug == request.TenantSlug);

        if (tenant == null)
            return null;

        var user = new AppUser
        {
            UserName = request.Email,
            Email = request.Email,
            FullName = request.FullName,
            TenantId = tenant.Id,
            Region = request.Region
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded) return null;

        // Assign role via ASP.NET Core Identity roles
        await _userManager.AddToRoleAsync(user, request.Role);

        return await BuildAuthResponseAsync(user, tenant.Name, request.Role);
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null || !user.IsActive) return null;

        var passwordOk = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!passwordOk) return null;

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? "StoreClerk";

        // Load tenant name (bypass query filter)
        var tenantName = await _db.Tenants
            .IgnoreQueryFilters()
            .Where(t => t.Id == user.TenantId)
            .Select(t => t.Name)
            .FirstOrDefaultAsync() ?? string.Empty;

        return await BuildAuthResponseAsync(user, tenantName, role);
    }

    public async Task<AuthResponse?> RefreshTokenAsync(string refreshToken)
    {
        // In production, store refresh tokens in DB; here we re-validate the token
        // and issue a new pair.  For demo purposes we parse the old token claims.
        // A production implementation should store hashed refresh tokens in the DB.
        var handler = new JwtSecurityTokenHandler();
        try
        {
            var jwt = handler.ReadJwtToken(refreshToken);
            var userId = jwt.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub)?.Value;
            if (userId == null) return null;

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || !user.IsActive) return null;

            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault() ?? "StoreClerk";
            var tenantName = await _db.Tenants
                .IgnoreQueryFilters()
                .Where(t => t.Id == user.TenantId)
                .Select(t => t.Name)
                .FirstOrDefaultAsync() ?? string.Empty;

            return await BuildAuthResponseAsync(user, tenantName, role);
        }
        catch
        {
            return null;
        }
    }

    // ────────────────────────────────────────────────────────────────────
    private Task<AuthResponse> BuildAuthResponseAsync(AppUser user, string tenantName, string role)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new Claim("tenantId", user.TenantId.ToString()),
            new Claim("role", role),
            new Claim("region", user.Region ?? string.Empty),
            new Claim("fullName", user.FullName),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["Jwt:Secret"] ?? throw new InvalidOperationException("JWT secret not configured")));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var accessToken = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: creds
        );

        // Refresh token: longer-lived JWT (7 days) with minimal claims
        var refreshClaims = new[] { new Claim(JwtRegisteredClaimNames.Sub, user.Id) };
        var refreshToken = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: refreshClaims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: creds
        );

        var handler = new JwtSecurityTokenHandler();

        var response = new AuthResponse(
            Token: handler.WriteToken(accessToken),
            RefreshToken: handler.WriteToken(refreshToken),
            User: new UserDto(
                Id: user.Id,
                Email: user.Email ?? string.Empty,
                FullName: user.FullName,
                Role: role,
                TenantId: user.TenantId.ToString(),
                TenantName: tenantName,
                Region: user.Region ?? string.Empty
            )
        );

        return Task.FromResult(response);
    }
}

