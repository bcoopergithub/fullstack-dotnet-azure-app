using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using SaasDashboard.Api.Data;
using SaasDashboard.Api.Models.DTOs;
using SaasDashboard.Api.Models.Entities;
using SaasDashboard.Api.Services;
using Xunit;

namespace SaasDashboard.Tests;

public class AuthServiceTests
{
    private static AppDbContext CreateInMemoryDb()
    {
        var tenantService = new CurrentTenantService();
        // SystemAdmin context so no query filter is applied in tests
        tenantService.SetTenant(Guid.Empty, "test", "SystemAdmin", "");

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options, tenantService);
    }

    private static IConfiguration BuildConfig() =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Secret"]   = "TestSecretKeyForUnitTestsThatIsLongEnough32Chars!!",
                ["Jwt:Issuer"]   = "TestIssuer",
                ["Jwt:Audience"] = "TestAudience"
            })
            .Build();

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsAuthResponse()
    {
        // Arrange
        var db = CreateInMemoryDb();
        var config = BuildConfig();

        var tenant = new Tenant { Id = Guid.NewGuid(), Name = "TestCorp", Slug = "testcorp" };
        db.Tenants.Add(tenant);
        await db.SaveChangesAsync();

        var userStoreMock = new Mock<IUserStore<AppUser>>();
        var userManagerMock = new Mock<UserManager<AppUser>>(
            userStoreMock.Object, null!, null!, null!, null!, null!, null!, null!, null!);

        var user = new AppUser
        {
            Id = Guid.NewGuid().ToString(),
            UserName = "test@example.com",
            Email = "test@example.com",
            FullName = "Test User",
            TenantId = tenant.Id,
            Region = "NSW",
            IsActive = true
        };

        userManagerMock.Setup(m => m.FindByEmailAsync("test@example.com"))
            .ReturnsAsync(user);
        userManagerMock.Setup(m => m.CheckPasswordAsync(user, "Password123!"))
            .ReturnsAsync(true);
        userManagerMock.Setup(m => m.GetRolesAsync(user))
            .ReturnsAsync(new List<string> { "StoreClerk" });

        var service = new AuthService(userManagerMock.Object, db, config);

        // Act
        var result = await service.LoginAsync(new LoginRequest("test@example.com", "Password123!"));

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result.Token);
        Assert.Equal("Test User", result.User.FullName);
        Assert.Equal("StoreClerk", result.User.Role);
    }

    [Fact]
    public async Task LoginAsync_InvalidPassword_ReturnsNull()
    {
        // Arrange
        var db = CreateInMemoryDb();
        var config = BuildConfig();

        var userStoreMock = new Mock<IUserStore<AppUser>>();
        var userManagerMock = new Mock<UserManager<AppUser>>(
            userStoreMock.Object, null!, null!, null!, null!, null!, null!, null!, null!);

        var user = new AppUser
        {
            UserName = "test@example.com",
            Email = "test@example.com",
            IsActive = true,
            TenantId = Guid.NewGuid()
        };

        userManagerMock.Setup(m => m.FindByEmailAsync("test@example.com"))
            .ReturnsAsync(user);
        userManagerMock.Setup(m => m.CheckPasswordAsync(user, "WrongPassword"))
            .ReturnsAsync(false);

        var service = new AuthService(userManagerMock.Object, db, config);

        // Act
        var result = await service.LoginAsync(new LoginRequest("test@example.com", "WrongPassword"));

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task LoginAsync_InactiveUser_ReturnsNull()
    {
        // Arrange
        var db = CreateInMemoryDb();
        var config = BuildConfig();

        var userStoreMock = new Mock<IUserStore<AppUser>>();
        var userManagerMock = new Mock<UserManager<AppUser>>(
            userStoreMock.Object, null!, null!, null!, null!, null!, null!, null!, null!);

        userManagerMock.Setup(m => m.FindByEmailAsync("inactive@example.com"))
            .ReturnsAsync(new AppUser { IsActive = false, TenantId = Guid.NewGuid() });

        var service = new AuthService(userManagerMock.Object, db, config);

        // Act
        var result = await service.LoginAsync(new LoginRequest("inactive@example.com", "Password123!"));

        // Assert
        Assert.Null(result);
    }
}

