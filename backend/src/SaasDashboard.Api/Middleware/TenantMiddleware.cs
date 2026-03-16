using System.IdentityModel.Tokens.Jwt;
using SaasDashboard.Api.Services;

namespace SaasDashboard.Api.Middleware;

/// <summary>
/// Reads the JWT on every request and populates ICurrentTenantService so that
/// EF Core Global Query Filters and controllers can use tenant / role context.
/// </summary>
public class TenantMiddleware
{
    private readonly RequestDelegate _next;

    public TenantMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ICurrentTenantService tenantService)
    {
        var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
        if (authHeader != null && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            var token = authHeader["Bearer ".Length..].Trim();
            try
            {
                var handler = new JwtSecurityTokenHandler();
                if (handler.CanReadToken(token))
                {
                    var jwt = handler.ReadJwtToken(token);
                    var tenantIdStr = jwt.Claims.FirstOrDefault(c => c.Type == "tenantId")?.Value;
                    var userId = jwt.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub)?.Value;
                    var role = jwt.Claims.FirstOrDefault(c => c.Type == "role")?.Value;
                    var region = jwt.Claims.FirstOrDefault(c => c.Type == "region")?.Value ?? string.Empty;

                    if (Guid.TryParse(tenantIdStr, out var tenantId) && userId != null && role != null)
                    {
                        tenantService.SetTenant(tenantId, userId, role, region);
                    }
                }
            }
            catch
            {
                // Invalid token — let the auth middleware return 401
            }
        }

        await _next(context);
    }
}

