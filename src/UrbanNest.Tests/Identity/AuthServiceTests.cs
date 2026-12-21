using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using UrbanNest.API.Data;
using UrbanNest.API.Features.Identity;
using Xunit;

namespace UrbanNest.Tests.Identity;

public class AuthServiceTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    private static AuthService CreateService(AppDbContext context)
    {
        var settings = Options.Create(new JwtSettings
        {
            Issuer = "UrbanNest.API",
            Audience = "UrbanNest.Portal",
            Key = "UnitTestingSuperSecretSigningKeyAtLeast32Chars!",
            ExpiryMinutes = 60
        });

        return new AuthService(
            context,
            new PasswordHasher<User>(),
            new JwtTokenService(settings));
    }

    private static async Task<User> SeedUserAsync(
        AppDbContext context,
        string email = "admin@urbannest.local",
        string password = "Password@123",
        UserRole role = UserRole.Admin,
        bool isActive = true)
    {
        var hasher = new PasswordHasher<User>();
        var user = new User
        {
            FullName = $"{role} User",
            Email = email,
            Role = role,
            IsActive = isActive,
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = hasher.HashPassword(user, password);

        context.Users.Add(user);
        await context.SaveChangesAsync();
        return user;
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsJwtTokenWithRoleAndIdentityClaims()
    {
        // Arrange
        using var context = CreateContext();
        var user = await SeedUserAsync(context, "admin@urbannest.local", "StrongPass@123", UserRole.Admin);
        var service = CreateService(context);

        // Act
        var (outcome, response) = await service.LoginAsync(new LoginRequest
        {
            Email = "admin@urbannest.local",
            Password = "StrongPass@123"
        });

        // Assert
        Assert.Equal(AuthLoginOutcome.Success, outcome);
        Assert.NotNull(response);
        Assert.False(string.IsNullOrWhiteSpace(response!.Token));
        Assert.Equal("admin@urbannest.local", response.User.Email);
        Assert.Equal(UserRole.Admin, response.User.Role);

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(response.Token);
        Assert.Equal(user.Id.ToString(), jwt.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
        Assert.Equal("Admin", jwt.Claims.First(c => c.Type == ClaimTypes.Role).Value);
    }

    [Theory]
    [InlineData("AGENT@URBANNEST.LOCAL")]
    [InlineData("  Agent@UrbanNest.local  ")]
    public async Task LoginAsync_EmailIsCaseInsensitiveAndTrimmed_Succeeds(string loginEmail)
    {
        // Arrange
        using var context = CreateContext();
        await SeedUserAsync(context, "agent@urbannest.local", "AgentPass@123", UserRole.Agent);
        var service = CreateService(context);

        // Act
        var (outcome, response) = await service.LoginAsync(new LoginRequest
        {
            Email = loginEmail,
            Password = "AgentPass@123"
        });

        // Assert
        Assert.Equal(AuthLoginOutcome.Success, outcome);
        Assert.Equal(UserRole.Agent, response!.User.Role);
    }

    [Fact]
    public async Task LoginAsync_WrongPassword_ReturnsInvalidCredentials()
    {
        // Arrange
        using var context = CreateContext();
        await SeedUserAsync(context, "admin@urbannest.local", "CorrectPass@123");
        var service = CreateService(context);

        // Act
        var (outcome, response) = await service.LoginAsync(new LoginRequest
        {
            Email = "admin@urbannest.local",
            Password = "WrongPassword"
        });

        // Assert
        Assert.Equal(AuthLoginOutcome.InvalidCredentials, outcome);
        Assert.Null(response);
    }

    [Fact]
    public async Task LoginAsync_UnknownEmail_ReturnsInvalidCredentials()
    {
        // Arrange
        using var context = CreateContext();
        var service = CreateService(context);

        // Act
        var (outcome, response) = await service.LoginAsync(new LoginRequest
        {
            Email = "nobody@urbannest.local",
            Password = "Password@123"
        });

        // Assert
        Assert.Equal(AuthLoginOutcome.InvalidCredentials, outcome);
        Assert.Null(response);
    }

    [Fact]
    public async Task LoginAsync_InactiveUser_ReturnsInactiveAccount()
    {
        // Arrange
        using var context = CreateContext();
        await SeedUserAsync(context, "inactive@urbannest.local", "Password@123", UserRole.Agent, isActive: false);
        var service = CreateService(context);

        // Act
        var (outcome, response) = await service.LoginAsync(new LoginRequest
        {
            Email = "inactive@urbannest.local",
            Password = "Password@123"
        });

        // Assert
        Assert.Equal(AuthLoginOutcome.InactiveAccount, outcome);
        Assert.Null(response);
    }

    [Fact]
    public async Task CreateUserAsync_ValidRequest_HashesPasswordAndSavesUser()
    {
        // Arrange
        using var context = CreateContext();
        var service = CreateService(context);

        // Act
        var (user, error) = await service.CreateUserAsync(new CreateUserRequest
        {
            FullName = "  Nadia Hussain  ",
            Email = "  Nadia@UrbanNest.local ",
            Password = "SecretPassword@99",
            Role = UserRole.Agent
        });

        // Assert
        Assert.Null(error);
        Assert.NotNull(user);
        Assert.Equal("Nadia Hussain", user!.FullName);
        Assert.Equal("nadia@urbannest.local", user.Email);
        Assert.Equal(UserRole.Agent, user.Role);

        var persisted = await context.Users.SingleAsync(u => u.Id == user.Id);
        Assert.NotEqual("SecretPassword@99", persisted.PasswordHash);
        var verify = new PasswordHasher<User>().VerifyHashedPassword(persisted, persisted.PasswordHash, "SecretPassword@99");
        Assert.Equal(PasswordVerificationResult.Success, verify);
    }

    [Fact]
    public async Task CreateUserAsync_DuplicateEmail_ReturnsError()
    {
        // Arrange
        using var context = CreateContext();
        await SeedUserAsync(context, "agent@urbannest.local", "Password@123", UserRole.Agent);
        var service = CreateService(context);

        // Act
        var (user, error) = await service.CreateUserAsync(new CreateUserRequest
        {
            FullName = "Duplicate",
            Email = "AGENT@URBANNEST.LOCAL",
            Password = "Password@123",
            Role = UserRole.Agent
        });

        // Assert
        Assert.Null(user);
        Assert.NotNull(error);
    }

    [Fact]
    public async Task UpdateUserStatusAsync_SelfDeactivation_ReturnsError()
    {
        // Arrange
        using var context = CreateContext();
        var admin = await SeedUserAsync(context, "admin@urbannest.local", "Password@123", UserRole.Admin);
        var service = CreateService(context);

        // Act
        var (user, error, notFound) = await service.UpdateUserStatusAsync(admin.Id, false, admin.Id);

        // Assert
        Assert.False(notFound);
        Assert.Null(user);
        Assert.NotNull(error);
    }

    [Fact]
    public async Task UpdateUserStatusAsync_OtherUser_UpdatesStatus()
    {
        // Arrange
        using var context = CreateContext();
        var admin = await SeedUserAsync(context, "admin@urbannest.local", "Password@123", UserRole.Admin);
        var agent = await SeedUserAsync(context, "agent@urbannest.local", "Password@123", UserRole.Agent);
        var service = CreateService(context);

        // Act
        var (user, error, notFound) = await service.UpdateUserStatusAsync(agent.Id, false, admin.Id);

        // Assert
        Assert.False(notFound);
        Assert.Null(error);
        Assert.NotNull(user);
        Assert.False(user!.IsActive);
    }

    [Fact]
    public async Task ChangePasswordAsync_ValidCurrentPassword_UpdatesPasswordHash()
    {
        // Arrange
        using var context = CreateContext();
        var user = await SeedUserAsync(context, "agent@urbannest.local", "OldPass@123", UserRole.Agent);
        var service = CreateService(context);

        // Act
        var (succeeded, error) = await service.ChangePasswordAsync(user.Id, new ChangePasswordRequest
        {
            CurrentPassword = "OldPass@123",
            NewPassword = "NewPass@456"
        });

        // Assert
        Assert.True(succeeded);
        Assert.Null(error);

        var (loginOutcome, _) = await service.LoginAsync(new LoginRequest
        {
            Email = "agent@urbannest.local",
            Password = "NewPass@456"
        });
        Assert.Equal(AuthLoginOutcome.Success, loginOutcome);
    }

    [Fact]
    public async Task ChangePasswordAsync_WrongCurrentPassword_ReturnsError()
    {
        // Arrange
        using var context = CreateContext();
        var user = await SeedUserAsync(context, "agent@urbannest.local", "OldPass@123", UserRole.Agent);
        var service = CreateService(context);

        // Act
        var (succeeded, error) = await service.ChangePasswordAsync(user.Id, new ChangePasswordRequest
        {
            CurrentPassword = "WrongPassword",
            NewPassword = "NewPass@456"
        });

        // Assert
        Assert.False(succeeded);
        Assert.NotNull(error);
    }
}
