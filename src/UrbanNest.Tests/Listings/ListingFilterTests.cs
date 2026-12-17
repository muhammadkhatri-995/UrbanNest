
using UrbanNest.API.Features.Listings;
using Xunit;

namespace UrbanNest.Tests.Listings;

public class ListingFilterTests
{
    // Chhota helper: type aur address ke saath property banata hai
    private static Property Make(
        string city,
        string title,
        PropertyType type = PropertyType.House,
        string address = "Test Address")
    {
        var property = TestData.BuildProperty(city, title);
        property.PropertyType = type;
        property.Address = address;
        return property;
    }

    // ---------- SEARCH ----------

    [Theory]
    [InlineData("apartment")]
    [InlineData("APARTMENT")]
    [InlineData("  Apartment  ")]
    public async Task GetListingsAsync_Search_MatchesTitleCaseInsensitive(string term)
    {
        // Arrange
        using var context = TestData.CreateContext();
        context.Properties.AddRange(
            Make("Karachi", "Sea View Apartment"),
            Make("Karachi", "Garden House"),
            Make("Karachi", "Corner Plot"));
        await context.SaveChangesAsync();

        var service = new ListingService(context);

        // Act
        var result = await service.GetListingsAsync(
            new ListingQueryParameters { Search = term });

        // Assert
        Assert.Equal(1, result.TotalCount);
        Assert.Equal("Sea View Apartment", result.Items[0].Title);
    }

    [Fact]
    public async Task GetListingsAsync_Search_MatchesAddress()
    {
        // Arrange
        using var context = TestData.CreateContext();
        context.Properties.AddRange(
            Make("Karachi", "House One", address: "Block 5, Clifton"),
            Make("Karachi", "House Two", address: "Block 9, Gulshan"));
        await context.SaveChangesAsync();

        var service = new ListingService(context);

        // Act
        var result = await service.GetListingsAsync(
            new ListingQueryParameters { Search = "clifton" });

        // Assert
        Assert.Equal(1, result.TotalCount);
        Assert.Equal("House One", result.Items[0].Title);
    }

    [Fact]
    public async Task GetListingsAsync_Search_NoMatch_ReturnsEmpty()
    {
        // Arrange
        using var context = TestData.CreateContext();
        context.Properties.AddRange(TestData.BuildProperties("Karachi", 3));
        await context.SaveChangesAsync();

        var service = new ListingService(context);

        // Act
        var result = await service.GetListingsAsync(
            new ListingQueryParameters { Search = "xyz-not-found" });

        // Assert
        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
    }

    // ---------- PROPERTY TYPE ----------

    [Fact]
    public async Task GetListingsAsync_PropertyTypeFilter_ReturnsOnlyThatType()
    {
        // Arrange: 2 Villa aur 3 House
        using var context = TestData.CreateContext();
        context.Properties.AddRange(
            Make("Lahore", "Villa A", PropertyType.Villa),
            Make("Lahore", "Villa B", PropertyType.Villa),
            Make("Lahore", "House A", PropertyType.House),
            Make("Lahore", "House B", PropertyType.House),
            Make("Lahore", "House C", PropertyType.House));
        await context.SaveChangesAsync();

        var service = new ListingService(context);

        // Act
        var result = await service.GetListingsAsync(
            new ListingQueryParameters { PropertyType = PropertyType.Villa });

        // Assert
        Assert.Equal(2, result.TotalCount);
        Assert.All(result.Items, item => Assert.Equal(PropertyType.Villa, item.PropertyType));
    }

    // ---------- COMBINED FILTERS ----------

    [Fact]
    public async Task GetListingsAsync_CityTypeAndSearch_AreCombinedWithAnd()
    {
        // Arrange
        using var context = TestData.CreateContext();
        context.Properties.AddRange(
            Make("Karachi", "Clifton Villa", PropertyType.Villa),
            Make("Karachi", "Clifton Apartment", PropertyType.Apartment),
            Make("Lahore", "Clifton Villa Lahore", PropertyType.Villa),
            Make("Karachi", "DHA Villa", PropertyType.Villa));
        await context.SaveChangesAsync();

        var service = new ListingService(context);

        // Act: Karachi + Villa + "clifton" => sirf "Clifton Villa" aani chahiye
        var result = await service.GetListingsAsync(new ListingQueryParameters
        {
            City = "Karachi",
            PropertyType = PropertyType.Villa,
            Search = "clifton"
        });

        // Assert
        Assert.Equal(1, result.TotalCount);
        Assert.Equal("Clifton Villa", result.Items[0].Title);
    }

    // ---------- CITIES ----------

    [Fact]
    public async Task GetCitiesAsync_ReturnsDistinctCitiesSortedAlphabetically()
    {
        // Arrange: Karachi 3 baar, Lahore 2 baar, Multan 1 baar
        using var context = TestData.CreateContext();
        context.Properties.AddRange(TestData.BuildProperties("Multan", 1));
        context.Properties.AddRange(TestData.BuildProperties("Karachi", 3));
        context.Properties.AddRange(TestData.BuildProperties("Lahore", 2));
        await context.SaveChangesAsync();

        var service = new ListingService(context);

        // Act
        var result = await service.GetCitiesAsync();

        // Assert: har city ek hi baar, A-Z order mein
        Assert.Equal(new List<string> { "Karachi", "Lahore", "Multan" }, result.ToList());
    }

    [Fact]
    public async Task GetCitiesAsync_EmptyDatabase_ReturnsEmptyList()
    {
        // Arrange
        using var context = TestData.CreateContext();
        var service = new ListingService(context);

        // Act
        var result = await service.GetCitiesAsync();

        // Assert
        Assert.Empty(result);
    }
}