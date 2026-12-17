using UrbanNest.API.Features.Listings;

using Xunit;

namespace UrbanNest.Tests.Listings;

public class ListingServiceTests
{
    // ---------- 1. RETRIEVING ----------

    [Fact]
    public async Task GetListingsAsync_NoFilter_ReturnsAllProperties()
    {
        // Arrange: 5 properties database mein daalo
        using var context = TestData.CreateContext();
        context.Properties.AddRange(TestData.BuildProperties("Karachi", 5));
        await context.SaveChangesAsync();

        var service = new ListingService(context);
        var query = new ListingQueryParameters { Page = 1, PageSize = 10 };

        // Act
        var result = await service.GetListingsAsync(query);

        // Assert
        Assert.Equal(5, result.Items.Count);
        Assert.Equal(5, result.TotalCount);
        Assert.Equal(1, result.TotalPages);
    }

    // ---------- 2. PAGINATION ----------

    [Fact]
    public async Task GetListingsAsync_MiddlePage_ReturnsPageSizeItemsWithCorrectMetadata()
    {
        // Arrange: 25 properties, page size 10 => 3 pages (10, 10, 5)
        using var context = TestData.CreateContext();
        context.Properties.AddRange(TestData.BuildProperties("Lahore", 25));
        await context.SaveChangesAsync();

        var service = new ListingService(context);
        var query = new ListingQueryParameters { Page = 2, PageSize = 10 };

        // Act
        var result = await service.GetListingsAsync(query);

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
    public async Task GetListingsAsync_LastPage_ReturnsRemainingItems()
    {
        // Arrange: 25 properties, aakhri page (page 3) par sirf 5 honi chahiyen
        using var context = TestData.CreateContext();
        context.Properties.AddRange(TestData.BuildProperties("Lahore", 25));
        await context.SaveChangesAsync();

        var service = new ListingService(context);
        var query = new ListingQueryParameters { Page = 3, PageSize = 10 };

        // Act
        var result = await service.GetListingsAsync(query);

        // Assert
        Assert.Equal(5, result.Items.Count);
        Assert.True(result.HasPreviousPage);
        Assert.False(result.HasNextPage);
    }

    [Fact]
    public async Task GetListingsAsync_DifferentPages_DoNotOverlap()
    {
        // Arrange
        using var context = TestData.CreateContext();
        context.Properties.AddRange(TestData.BuildProperties("Islamabad", 25));
        await context.SaveChangesAsync();

        var service = new ListingService(context);

        // Act: page 1 aur page 2 alag alag mangwao
        var page1 = await service.GetListingsAsync(new ListingQueryParameters { Page = 1, PageSize = 10 });
        var page2 = await service.GetListingsAsync(new ListingQueryParameters { Page = 2, PageSize = 10 });

        // Assert: koi property dono pages mein nahi honi chahiye
        var page1Ids = page1.Items.Select(p => p.Id).ToList();
        var page2Ids = page2.Items.Select(p => p.Id).ToList();

        Assert.Empty(page1Ids.Intersect(page2Ids));
    }

    // ---------- 3. CITY FILTERING ----------

    [Theory]
    [InlineData("Karachi")]
    [InlineData("karachi")]
    [InlineData("KARACHI")]
    [InlineData("  Karachi  ")]
    public async Task GetListingsAsync_CityFilter_IsCaseInsensitiveAndTrimmed(string cityInput)
    {
        // Arrange: Karachi ki 3 aur Lahore ki 2 properties
        using var context = TestData.CreateContext();
        context.Properties.AddRange(TestData.BuildProperties("Karachi", 3));
        context.Properties.AddRange(TestData.BuildProperties("Lahore", 2));
        await context.SaveChangesAsync();

        var service = new ListingService(context);
        var query = new ListingQueryParameters { Page = 1, PageSize = 10, City = cityInput };

        // Act
        var result = await service.GetListingsAsync(query);

        // Assert: city kaisi bhi likhi ho, 3 hi aani chahiyen
        Assert.Equal(3, result.TotalCount);
        Assert.Equal(3, result.Items.Count);
    }

    [Fact]
    public async Task GetListingsAsync_CityFilter_ReturnsOnlyThatCity()
    {
        // Arrange
        using var context = TestData.CreateContext();
        context.Properties.AddRange(TestData.BuildProperties("Karachi", 3));
        context.Properties.AddRange(TestData.BuildProperties("Lahore", 2));
        await context.SaveChangesAsync();

        var service = new ListingService(context);
        var query = new ListingQueryParameters { Page = 1, PageSize = 10, City = "Lahore" };

        // Act
        var result = await service.GetListingsAsync(query);

        // Assert: har item ki city Lahore honi chahiye
        Assert.All(result.Items, item => Assert.Equal("Lahore", item.City));
    }

    // ---------- 4. EMPTY RESULTS ----------

    [Fact]
    public async Task GetListingsAsync_UnknownCity_ReturnsEmptyResult()
    {
        // Arrange: database mein sirf Karachi hai
        using var context = TestData.CreateContext();
        context.Properties.AddRange(TestData.BuildProperties("Karachi", 3));
        await context.SaveChangesAsync();

        var service = new ListingService(context);
        var query = new ListingQueryParameters { Page = 1, PageSize = 10, City = "London" };

        // Act
        var result = await service.GetListingsAsync(query);

        // Assert
        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
        Assert.Equal(0, result.TotalPages);
        Assert.False(result.HasNextPage);
    }

    [Fact]
    public async Task GetListingsAsync_EmptyDatabase_ReturnsEmptyResult()
    {
        // Arrange: koi data nahi
        using var context = TestData.CreateContext();
        var service = new ListingService(context);
        var query = new ListingQueryParameters { Page = 1, PageSize = 10 };

        // Act
        var result = await service.GetListingsAsync(query);

        // Assert
        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
    }

    [Fact]
    public async Task GetListingsAsync_PageBeyondLastPage_ReturnsEmptyItemsButCorrectTotal()
    {
        // Arrange: sirf 5 properties, lekin page 3 maanga
        using var context = TestData.CreateContext();
        context.Properties.AddRange(TestData.BuildProperties("Multan", 5));
        await context.SaveChangesAsync();

        var service = new ListingService(context);
        var query = new ListingQueryParameters { Page = 3, PageSize = 10 };

        // Act
        var result = await service.GetListingsAsync(query);

        // Assert
        Assert.Empty(result.Items);
        Assert.Equal(5, result.TotalCount);
        Assert.False(result.HasNextPage);
    }

    // ---------- 5. ORDERING ----------

    [Fact]
    public async Task GetListingsAsync_ReturnsNewestPropertiesFirst()
    {
        // Arrange: CreatedAt alag alag (3, 1 aur 2 din purani)
        using var context = TestData.CreateContext();
        context.Properties.AddRange(
            TestData.BuildProperty("Karachi", "Oldest", daysAgo: 3),
            TestData.BuildProperty("Karachi", "Newest", daysAgo: 1),
            TestData.BuildProperty("Karachi", "Middle", daysAgo: 2));
        await context.SaveChangesAsync();

        var service = new ListingService(context);
        var query = new ListingQueryParameters { Page = 1, PageSize = 10 };

        // Act
        var result = await service.GetListingsAsync(query);

        // Assert: naya pehle, purana aakhir mein
        var titles = result.Items.Select(p => p.Title).ToList();
        Assert.Equal(new[] { "Newest", "Middle", "Oldest" }, titles);
    }

    // ---------- 6. GET BY ID ----------

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsProperty()
    {
        // Arrange
        using var context = TestData.CreateContext();
        var property = TestData.BuildProperty("Peshawar", "Target Property");
        context.Properties.Add(property);
        await context.SaveChangesAsync();

        var service = new ListingService(context);

        // Act: SaveChanges ke baad property.Id mein database ne asli Id daal di hai
        var result = await service.GetByIdAsync(property.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Target Property", result!.Title);
        Assert.Equal("Peshawar", result.City);
    }

    [Fact]
    public async Task GetByIdAsync_UnknownId_ReturnsNull()
    {
        // Arrange
        using var context = TestData.CreateContext();
        var service = new ListingService(context);

        // Act
        var result = await service.GetByIdAsync(99999);

        // Assert
        Assert.Null(result);
    }
}