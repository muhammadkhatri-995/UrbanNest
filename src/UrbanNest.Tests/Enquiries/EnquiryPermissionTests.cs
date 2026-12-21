using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using UrbanNest.API.Features.Dashboard;
using UrbanNest.API.Features.Enquiries;
using UrbanNest.API.Features.Identity;
using UrbanNest.API.Features.Listings;
using Xunit;

namespace UrbanNest.Tests.Enquiries;

public class EnquiryPermissionTests
{
    private static async Task<(User AgentA, User AgentB)> SeedAgentsAsync(API.Data.AppDbContext context)
    {
        var agentA = new User
        {
            FullName = "Agent Alpha",
            Email = "alpha@urbannest.local",
            PasswordHash = "hash",
            Role = UserRole.Agent
        };

        var agentB = new User
        {
            FullName = "Agent Beta",
            Email = "beta@urbannest.local",
            PasswordHash = "hash",
            Role = UserRole.Agent
        };

        context.Users.AddRange(agentA, agentB);
        await context.SaveChangesAsync();
        return (agentA, agentB);
    }

    [Fact]
    public async Task CreateAsync_WithCreatedByUserId_StoresOwnershipAndCreatorName()
    {
        // Arrange
        using var context = TestData.CreateContext();
        var (agentA, _) = await SeedAgentsAsync(context);
        var property = TestData.BuildProperty("Karachi", "Clifton Flat");
        context.Properties.Add(property);
        await context.SaveChangesAsync();

        var service = new EnquiryService(context);
        var request = TestData.BuildCreateRequest(property.Id, buyerName: "Tariq");

        // Act
        var created = await service.CreateAsync(request, createdByUserId: agentA.Id);

        // Assert
        Assert.NotNull(created);
        Assert.Equal(agentA.Id, created!.CreatedByUserId);
        Assert.Equal("Agent Alpha", created.CreatedByUserName);
    }

    [Fact]
    public async Task GetEnquiriesAsync_RestrictedToAgent_ReturnsOnlyPermittedRecords()
    {
        // Arrange
        using var context = TestData.CreateContext();
        var (agentA, agentB) = await SeedAgentsAsync(context);
        var property = TestData.BuildProperty("Lahore", "DHA House");
        context.Properties.Add(property);
        await context.SaveChangesAsync();

        var service = new EnquiryService(context);
        await service.CreateAsync(TestData.BuildCreateRequest(property.Id, buyerName: "Buyer A1"), agentA.Id);
        await service.CreateAsync(TestData.BuildCreateRequest(property.Id, buyerName: "Buyer A2"), agentA.Id);
        await service.CreateAsync(TestData.BuildCreateRequest(property.Id, buyerName: "Buyer B1"), agentB.Id);

        // Act: Agent A sirf apni 2 enquiries dekhe, Admin sab 3 dekhe
        var agentResult = await service.GetEnquiriesAsync(new EnquiryQueryParameters(), restrictToUserId: agentA.Id);
        var adminResult = await service.GetEnquiriesAsync(new EnquiryQueryParameters(), restrictToUserId: null);

        // Assert
        Assert.Equal(2, agentResult.TotalCount);
        Assert.All(agentResult.Items, e => Assert.Equal(agentA.Id, e.CreatedByUserId));
        Assert.Equal(3, adminResult.TotalCount);
    }

    [Fact]
    public async Task GetByIdAsync_RestrictedToOtherAgent_ReturnsNull()
    {
        // Arrange
        using var context = TestData.CreateContext();
        var (agentA, agentB) = await SeedAgentsAsync(context);
        var property = TestData.BuildProperty("Islamabad", "F-11 Apartment");
        context.Properties.Add(property);
        await context.SaveChangesAsync();

        var service = new EnquiryService(context);
        var created = await service.CreateAsync(TestData.BuildCreateRequest(property.Id, buyerName: "Private Buyer"), agentA.Id);

        // Act
        var agentBView = await service.GetByIdAsync(created!.Id, restrictToUserId: agentB.Id);
        var adminView = await service.GetByIdAsync(created.Id, restrictToUserId: null);

        // Assert
        Assert.Null(agentBView);
        Assert.NotNull(adminView);
    }

    [Fact]
    public void Controllers_HaveExpectedRoleAuthorizationAttributes()
    {
        // Listings: authenticated Admin or Agent
        Assert.NotNull(typeof(ListingsController).GetCustomAttribute<AuthorizeAttribute>());

        // Dashboard: Admin or Agent
        var dashboardAuth = typeof(DashboardController).GetCustomAttribute<AuthorizeAttribute>();
        Assert.NotNull(dashboardAuth);
        Assert.Contains("Admin", dashboardAuth!.Roles!);
        Assert.Contains("Agent", dashboardAuth.Roles!);

        // Enquiries: class allows Admin,Agent; Create is Agent only; UpdateStatus is Admin only
        var enquiriesAuth = typeof(EnquiriesController).GetCustomAttribute<AuthorizeAttribute>();
        Assert.NotNull(enquiriesAuth);
        Assert.Contains("Admin", enquiriesAuth!.Roles!);
        Assert.Contains("Agent", enquiriesAuth.Roles!);

        var createAuth = typeof(EnquiriesController)
            .GetMethod(nameof(EnquiriesController.CreateEnquiry))!
            .GetCustomAttribute<AuthorizeAttribute>();
        Assert.Equal(nameof(UserRole.Agent), createAuth?.Roles);

        var statusAuth = typeof(EnquiriesController)
            .GetMethod(nameof(EnquiriesController.UpdateStatus))!
            .GetCustomAttribute<AuthorizeAttribute>();
        Assert.Equal(nameof(UserRole.Admin), statusAuth?.Roles);

        // Users: Admin only
        var usersAuth = typeof(UsersController).GetCustomAttribute<AuthorizeAttribute>();
        Assert.Equal(nameof(UserRole.Admin), usersAuth?.Roles);

        // AuthController.Login: AllowAnonymous
        var loginAllowAnon = typeof(AuthController)
            .GetMethod(nameof(AuthController.Login))!
            .GetCustomAttribute<AllowAnonymousAttribute>();
        Assert.NotNull(loginAllowAnon);
    }
}
