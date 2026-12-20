using Microsoft.EntityFrameworkCore;
using UrbanNest.API.Features.Enquiries;
using Xunit;

namespace UrbanNest.Tests.Enquiries;

public class EnquiryServiceTests
{
    // ---------- 1. CREATE ----------

    [Fact]
    public async Task CreateAsync_ValidRequest_SavesTrimmedEnquiryWithPendingStatus()
    {
        // Arrange: pehle ek property database mein daalo
        using var context = TestData.CreateContext();
        var property = TestData.BuildProperty("Karachi", "Clifton Sea View Apartment");
        context.Properties.Add(property);
        await context.SaveChangesAsync();

        var service = new EnquiryService(context);
        var request = TestData.BuildCreateRequest(
            property.Id,
            buyerName: "  Sara Ali  ",
            buyerEmail: "  sara@example.com  ",
            buyerPhone: "  +92 321 7654321  ",
            message: "  Please share floor plan and visiting hours.  ");

        // Act
        var result = await service.CreateAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.True(result!.Id > 0);
        Assert.Equal("Sara Ali", result.BuyerName);
        Assert.Equal("sara@example.com", result.BuyerEmail);
        Assert.Equal("+92 321 7654321", result.BuyerPhone);
        Assert.Equal("Please share floor plan and visiting hours.", result.Message);
        Assert.Equal(EnquiryStatus.pending, result.Status);
        Assert.Equal(property.Id, result.PropertyId);
        Assert.Equal("Clifton Sea View Apartment", result.PropertyTitle);
        Assert.Equal("Karachi", result.PropertyCity);

        // Database mein bhi save hona chahiye
        Assert.Equal(1, await context.Enquiries.CountAsync());
    }

    [Fact]
    public async Task CreateAsync_NonExistentProperty_ReturnsNullAndDoesNotSave()
    {
        // Arrange: khali database, koi property maujood nahi
        using var context = TestData.CreateContext();
        var service = new EnquiryService(context);
        var request = TestData.BuildCreateRequest(propertyId: 99999);

        // Act
        var result = await service.CreateAsync(request);

        // Assert
        Assert.Null(result);
        Assert.Equal(0, await context.Enquiries.CountAsync());
    }

    // ---------- 2. RETRIEVING ----------

    [Fact]
    public async Task GetEnquiriesAsync_NoFilter_ReturnsAllEnquiries()
    {
        // Arrange: 5 enquiries database mein daalo
        using var context = TestData.CreateContext();
        var property = TestData.BuildProperty("Lahore", "DHA Phase 5 House");
        context.Properties.Add(property);
        await context.SaveChangesAsync();

        context.Enquiries.AddRange(TestData.BuildEnquiries(property.Id, 5));
        await context.SaveChangesAsync();

        var service = new EnquiryService(context);
        var query = new EnquiryQueryParameters { Page = 1, PageSize = 10 };

        // Act
        var result = await service.GetEnquiriesAsync(query);

        // Assert
        Assert.Equal(5, result.Items.Count);
        Assert.Equal(5, result.TotalCount);
        Assert.Equal(1, result.TotalPages);
        Assert.All(result.Items, item =>
        {
            Assert.Equal("DHA Phase 5 House", item.PropertyTitle);
            Assert.Equal("Lahore", item.PropertyCity);
        });
    }

    // ---------- 3. PAGINATION ----------

    [Fact]
    public async Task GetEnquiriesAsync_MiddlePage_ReturnsPageSizeItemsWithCorrectMetadata()
    {
        // Arrange: 25 enquiries, page size 10 => 3 pages (10, 10, 5)
        using var context = TestData.CreateContext();
        var property = TestData.BuildProperty("Lahore", "Gulberg Apartment");
        context.Properties.Add(property);
        await context.SaveChangesAsync();

        context.Enquiries.AddRange(TestData.BuildEnquiries(property.Id, 25));
        await context.SaveChangesAsync();

        var service = new EnquiryService(context);
        var query = new EnquiryQueryParameters { Page = 2, PageSize = 10 };

        // Act
        var result = await service.GetEnquiriesAsync(query);

        // Assert
        Assert.Equal(10, result.Items.Count);
        Assert.Equal(2, result.Page);
        Assert.Equal(10, result.PageSize);
        Assert.Equal(25, result.TotalCount);
        Assert.Equal(3, result.TotalPages);
        Assert.True(result.HasPreviousPage);
        Assert.True(result.HasNextPage);
    }

    [Fact]
    public async Task GetEnquiriesAsync_LastPage_ReturnsRemainingItems()
    {
        // Arrange: 25 enquiries, aakhri page (page 3) par sirf 5 honi chahiyen
        using var context = TestData.CreateContext();
        var property = TestData.BuildProperty("Karachi", "Bahria Plot");
        context.Properties.Add(property);
        await context.SaveChangesAsync();

        context.Enquiries.AddRange(TestData.BuildEnquiries(property.Id, 25));
        await context.SaveChangesAsync();

        var service = new EnquiryService(context);
        var query = new EnquiryQueryParameters { Page = 3, PageSize = 10 };

        // Act
        var result = await service.GetEnquiriesAsync(query);

        // Assert
        Assert.Equal(5, result.Items.Count);
        Assert.True(result.HasPreviousPage);
        Assert.False(result.HasNextPage);
    }

    [Fact]
    public async Task GetEnquiriesAsync_DifferentPages_DoNotOverlap()
    {
        // Arrange
        using var context = TestData.CreateContext();
        var property = TestData.BuildProperty("Islamabad", "F-11 Residence");
        context.Properties.Add(property);
        await context.SaveChangesAsync();

        context.Enquiries.AddRange(TestData.BuildEnquiries(property.Id, 25));
        await context.SaveChangesAsync();

        var service = new EnquiryService(context);

        // Act
        var page1 = await service.GetEnquiriesAsync(new EnquiryQueryParameters { Page = 1, PageSize = 10 });
        var page2 = await service.GetEnquiriesAsync(new EnquiryQueryParameters { Page = 2, PageSize = 10 });

        // Assert
        var page1Ids = page1.Items.Select(e => e.Id).ToList();
        var page2Ids = page2.Items.Select(e => e.Id).ToList();

        Assert.Empty(page1Ids.Intersect(page2Ids));
    }

    // ---------- 4. EMPTY RESULTS ----------

    [Fact]
    public async Task GetEnquiriesAsync_EmptyDatabase_ReturnsEmptyResult()
    {
        // Arrange
        using var context = TestData.CreateContext();
        var service = new EnquiryService(context);
        var query = new EnquiryQueryParameters { Page = 1, PageSize = 10 };

        // Act
        var result = await service.GetEnquiriesAsync(query);

        // Assert
        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
        Assert.Equal(0, result.TotalPages);
        Assert.False(result.HasNextPage);
    }

    [Fact]
    public async Task GetEnquiriesAsync_PageBeyondLastPage_ReturnsEmptyItemsButCorrectTotal()
    {
        // Arrange: sirf 5 enquiries, lekin page 3 maanga
        using var context = TestData.CreateContext();
        var property = TestData.BuildProperty("Multan", "Bosan Road Villa");
        context.Properties.Add(property);
        await context.SaveChangesAsync();

        context.Enquiries.AddRange(TestData.BuildEnquiries(property.Id, 5));
        await context.SaveChangesAsync();

        var service = new EnquiryService(context);
        var query = new EnquiryQueryParameters { Page = 3, PageSize = 10 };

        // Act
        var result = await service.GetEnquiriesAsync(query);

        // Assert
        Assert.Empty(result.Items);
        Assert.Equal(5, result.TotalCount);
        Assert.False(result.HasNextPage);
    }

    // ---------- 5. ORDERING ----------

    [Fact]
    public async Task GetEnquiriesAsync_ReturnsNewestEnquiriesFirst()
    {
        // Arrange: CreatedAt alag alag (3, 1 aur 2 din purani)
        using var context = TestData.CreateContext();
        var property = TestData.BuildProperty("Karachi", "DHA Villa");
        context.Properties.Add(property);
        await context.SaveChangesAsync();

        context.Enquiries.AddRange(
            TestData.BuildEnquiry(property.Id, "Oldest Buyer", daysAgo: 3),
            TestData.BuildEnquiry(property.Id, "Newest Buyer", daysAgo: 1),
            TestData.BuildEnquiry(property.Id, "Middle Buyer", daysAgo: 2));
        await context.SaveChangesAsync();

        var service = new EnquiryService(context);
        var query = new EnquiryQueryParameters { Page = 1, PageSize = 10 };

        // Act
        var result = await service.GetEnquiriesAsync(query);

        // Assert: nayi enquiry pehle, purani aakhir mein
        var names = result.Items.Select(e => e.BuyerName).ToList();
        Assert.Equal(new[] { "Newest Buyer", "Middle Buyer", "Oldest Buyer" }, names);
    }

    // ---------- 6. GET BY ID ----------

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsEnquiryWithPropertyInfo()
    {
        // Arrange
        using var context = TestData.CreateContext();
        var property = TestData.BuildProperty("Peshawar", "Hayatabad Villa");
        context.Properties.Add(property);
        await context.SaveChangesAsync();

        var enquiry = TestData.BuildEnquiry(property.Id, "Bilal Tariq");
        context.Enquiries.Add(enquiry);
        await context.SaveChangesAsync();

        var service = new EnquiryService(context);

        // Act
        var result = await service.GetByIdAsync(enquiry.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Bilal Tariq", result!.BuyerName);
        Assert.Equal("Hayatabad Villa", result.PropertyTitle);
        Assert.Equal("Peshawar", result.PropertyCity);
    }

    [Fact]
    public async Task GetByIdAsync_UnknownId_ReturnsNull()
    {
        // Arrange
        using var context = TestData.CreateContext();
        var service = new EnquiryService(context);

        // Act
        var result = await service.GetByIdAsync(99999);

        // Assert
        Assert.Null(result);
    }

    // ---------- 7. UPDATE STATUS ----------

    [Theory]
    [InlineData(EnquiryStatus.contracted)]
    [InlineData(EnquiryStatus.closed)]
    [InlineData(EnquiryStatus.pending)]
    public async Task UpdateStatusAsync_ExistingId_UpdatesAndPersistsStatus(EnquiryStatus newStatus)
    {
        // Arrange
        using var context = TestData.CreateContext();
        var property = TestData.BuildProperty("Islamabad", "Blue Area Office");
        context.Properties.Add(property);
        await context.SaveChangesAsync();

        var enquiry = TestData.BuildEnquiry(property.Id, "Zainab Malik", EnquiryStatus.pending);
        context.Enquiries.Add(enquiry);
        await context.SaveChangesAsync();

        var service = new EnquiryService(context);

        // Act
        var result = await service.UpdateStatusAsync(enquiry.Id, newStatus);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(newStatus, result!.Status);

        var persisted = await context.Enquiries.FindAsync(enquiry.Id);
        Assert.NotNull(persisted);
        Assert.Equal(newStatus, persisted!.Status);
    }

    [Fact]
    public async Task UpdateStatusAsync_UnknownId_ReturnsNull()
    {
        // Arrange
        using var context = TestData.CreateContext();
        var service = new EnquiryService(context);

        // Act
        var result = await service.UpdateStatusAsync(99999, EnquiryStatus.closed);

        // Assert
        Assert.Null(result);
    }
}
