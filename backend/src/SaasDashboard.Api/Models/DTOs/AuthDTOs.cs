namespace SaasDashboard.Api.Models.DTOs;

public record RegisterRequest(
    string Email,
    string Password,
    string FullName,
    string TenantSlug,
    string Role,
    string Region = ""
);

public record LoginRequest(
    string Email,
    string Password
);

public record AuthResponse(
    string Token,
    string RefreshToken,
    UserDto User
);

public record UserDto(
    string Id,
    string Email,
    string FullName,
    string Role,
    string TenantId,
    string TenantName,
    string Region
);

public record RefreshTokenRequest(
    string RefreshToken
);

