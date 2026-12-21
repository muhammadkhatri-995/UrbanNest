using UrbanNest.API.Features.Dashboard;
using UrbanNest.API.Features.Enquiries;
using UrbanNest.API.Features.Identity;
using UrbanNest.API.Features.Listings;
using UrbanNest.Tests.Enquiries;
using Xunit;

namespace UrbanNest.Tests.Dashboard;

public class DashboardServiceTests
{
    [Fact]
    public async Task GetSummaryAsync_ReturnsCorrectCountsAndRoleScopedEnquiries()
    {
        // Arrange
        using var context = TestData.CreateContext();
        var agent = new User
        {
            FullName = "Agent One",
            Email = "agent1@urbannest.local",
            PasswordHash = "hash",
            Role = UserRole.Agent
        };
        var otherAgent = new User
        {
            FullName = "Agent Two",
            Email = "agent2@urbannest.local",
            PasswordHash = "hash",
            Role = UserRole.Agent
        };
        context.Users.AddRange(agent, otherAgent);

        var p1 = TestData.BuildProperty("Karachi", "Available Villa");
        p1.Status = ListingStatus.Available;
        p1.PropertyType = PropertyType.Villa;

        var p2 = TestData.BuildProperty("Lahore", "Sold House");
        p2.Status = ListingStatus.Sold;
        p2.PropertyType = PropertyType.House;

        context.Properties.AddRange(p1, p2);
        await context.SaveChangesAsync();

        var e1 = TestData.BuildEnquiry(p1.Id, "Buyer 1", EnquiryStatus.pending);
        e1.CreatedByUserId = agent.Id;

        var e2 = TestData.BuildEnquiry(p1.Id, "Buyer 2", EnquiryStatus.closed);
        e2.CreatedByUserId = agent.Id;

        var e3 = TestData.BuildEnquiry(p2.Id, "Buyer 3", EnquiryStatus.pending);
        e3.CreatedByUserId = otherAgent.Id;

        context.Enquiries.AddRange(e1, e2, e3);
        await context.SaveChangesAsync();

        var service = new DashboardService(context);

        // Act
        var adminSummary = await service.GetSummaryAsync(restrictToUserId: null);
        var agentSummary = await service.GetSummaryAsync(restrictToUserId: agent.Id);

        // Assert
        Assert.Equal(2, adminSummary.TotalProperties);
        Assert.Equal(1, adminSummary.ActiveListings);
        Assert.Equal(3, adminSummary.TotalEnquiries);
        Assert.Equal(2, adminSummary.PendingEnquiries);
        Assert.Equal(2, adminSummary.RecentProperties.Count);
        Assert.Equal(3, adminSummary.RecentEnquiries.Count);

        Assert.Equal(2, agentSummary.TotalEnquiries);
        Assert.Equal(1, agentSummary.PendingEnquiries);
        Assert.Equal(2, agentSummary.RecentEnquiries.Count);
    }
}
