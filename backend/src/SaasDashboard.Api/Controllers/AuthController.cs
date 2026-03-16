using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaasDashboard.Api.Models.DTOs;
using SaasDashboard.Api.Services;

namespace SaasDashboard.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>Register a new user under an existing tenant.</summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var result = await _authService.RegisterAsync(request);
        if (result == null)
            return BadRequest(new { message = "Registration failed. Check tenant slug, email, or password policy." });

        return Ok(result);
    }

    /// <summary>Authenticate and receive a JWT + refresh token.</summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);
        if (result == null)
            return Unauthorized(new { message = "Invalid credentials." });

        return Ok(result);
    }

    /// <summary>Exchange a refresh token for a new token pair.</summary>
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request)
    {
        var result = await _authService.RefreshTokenAsync(request.RefreshToken);
        if (result == null)
            return Unauthorized(new { message = "Invalid or expired refresh token." });

        return Ok(result);
    }

    /// <summary>Returns the current user's profile from their JWT claims.</summary>
    [HttpGet("me")]
    [Authorize]
    public IActionResult Me([FromServices] ICurrentTenantService tenant)
    {
        return Ok(new
        {
            UserId = tenant.UserId,
            TenantId = tenant.TenantId,
            Role = tenant.UserRole,
            Region = tenant.UserRegion
        });
    }
}

