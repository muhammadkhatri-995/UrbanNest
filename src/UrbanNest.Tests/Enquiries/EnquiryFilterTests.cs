using UrbanNest.API.Features.Enquiries;
using Xunit;

namespace UrbanNest.Tests.Enquiries;

public class EnquiryFilterTests
{
    // ---------- STATUS FILTER ----------

    [Theory]
    [InlineData(EnquiryStatus.pending, 2)]
    [InlineData(EnquiryStatus.contracted, 1)]
    [InlineData(EnquiryStatus.closed, 1)]
    public async Task GetEnquiriesAsync_StatusFilter_ReturnsOnlyThatStatus(
        EnquiryStatus targetStatus,
        int expectedCount)
    {
        // Arrange
        using var context = TestData.CreateContext();
        var property = TestData.BuildProperty("Karachi", "Clifton Apartment");
        context.Properties.Add(property);
        await context.SaveChangesAsync();

        context.Enquiries.AddRange(
            TestData.BuildEnquiry(property.Id, "Buyer 1", EnquiryStatus.pending),
            TestData.BuildEnquiry(property.Id, "Buyer 2", EnquiryStatus.pending),
            TestData.BuildEnquiry(property.Id, "Buyer 3", EnquiryStatus.contracted),
            TestData.BuildEnquiry(property.Id, "Buyer 4", EnquiryStatus.closed));
        await context.SaveChangesAsync();

        var service = new EnquiryService(context);

        // Act
        var result = await service.GetEnquiriesAsync(
            new EnquiryQueryParameters { Status = targetStatus });

        // Assert
        Assert.Equal(expectedCount, result.TotalCount);
        Assert.All(result.Items, item => Assert.Equal(targetStatus, item.Status));
    }

    // ---------- PROPERTY ID FILTER ----------

    [Fact]
    public async Task GetEnquiriesAsync_PropertyIdFilter_ReturnsOnlyThatPropertyEnquiries()
    {
        // Arrange: 2 properties, pehli par 2 enquiries, doosri par 1
        using var context = TestData.CreateContext();
        var propertyA = TestData.BuildProperty("Karachi", "Property Alpha");
        var propertyB = TestData.BuildProperty("Lahore", "Property Beta");
        context.Properties.AddRange(propertyA, propertyB);
        await context.SaveChangesAsync();

        context.Enquiries.AddRange(
            TestData.BuildEnquiry(propertyA.Id, "Ahmed"),
            TestData.BuildEnquiry(propertyA.Id, "Fatima"),
            TestData.BuildEnquiry(propertyB.Id, "Usman"));
        await context.SaveChangesAsync();

        var service = new EnquiryService(context);

        // Act
        var result = await service.GetEnquiriesAsync(
            new EnquiryQueryParameters { PropertyId = propertyA.Id });

        // Assert
        Assert.Equal(2, result.TotalCount);
        Assert.All(result.Items, item => Assert.Equal(propertyA.Id, item.PropertyId));
    }

    // ---------- SEARCH FILTER ----------

    [Theory]
    [InlineData("ahmed")]
    [InlineData("AHMED")]
    [InlineData("  Ahmed  ")]
    public async Task GetEnquiriesAsync_Search_MatchesBuyerNameCaseInsensitive(string term)
    {
        // Arrange
        using var context = TestData.CreateContext();
        var property = TestData.BuildProperty("Karachi", "Sea View Flat");
        context.Properties.Add(property);
        await context.SaveChangesAsync();

        context.Enquiries.AddRange(
            TestData.BuildEnquiry(property.Id, "Ahmed Raza", buyerEmail: "raza@example.com"),
            TestData.BuildEnquiry(property.Id, "Zainab Noor", buyerEmail: "zainab@example.com"));
        await context.SaveChangesAsync();

        var service = new EnquiryService(context);

        // Act
        var result = await service.GetEnquiriesAsync(
            new EnquiryQueryParameters { Search = term });

        // Assert
        Assert.Equal(1, result.TotalCount);
        Assert.Equal("Ahmed Raza", result.Items[0].BuyerName);
    }

    [Fact]
    public async Task GetEnquiriesAsync_Search_MatchesBuyerEmail()
    {
        // Arrange
        using var context = TestData.CreateContext();
        var property = TestData.BuildProperty("Lahore", "Johar Town House");
        context.Properties.Add(property);
        await context.SaveChangesAsync();

        context.Enquiries.AddRange(
            TestData.BuildEnquiry(property.Id, "Hassan", buyerEmail: "hassan.vip@domain.pk"),
            TestData.BuildEnquiry(property.Id, "Ali", buyerEmail: "ali@other.com"));
        await context.SaveChangesAsync();

        var service = new EnquiryService(context);

        // Act
        var result = await service.GetEnquiriesAsync(
            new EnquiryQueryParameters { Search = "DOMAIN.PK" });

        // Assert
        Assert.Equal(1, result.TotalCount);
        Assert.Equal("Hassan", result.Items[0].BuyerName);
    }

    [Fact]
    public async Task GetEnquiriesAsync_Search_MatchesBuyerPhone()
    {
        // Arrange
        using var context = TestData.CreateContext();
        var property = TestData.BuildProperty("Islamabad", "E-7 House");
        context.Properties.Add(property);
        await context.SaveChangesAsync();

        context.Enquiries.AddRange(
            TestData.BuildEnquiry(property.Id, "Kamran", buyerPhone: "+92 333 9876543"),
            TestData.BuildEnquiry(property.Id, "Nadia", buyerPhone: "+92 300 1112233"));
        await context.SaveChangesAsync();

        var service = new EnquiryService(context);

        // Act
        var result = await service.GetEnquiriesAsync(
            new EnquiryQueryParameters { Search = "9876543" });

        // Assert
        Assert.Equal(1, result.TotalCount);
        Assert.Equal("Kamran", result.Items[0].BuyerName);
    }

    [Fact]
    public async Task GetEnquiriesAsync_Search_MatchesPropertyTitle()
    {
        // Arrange
        using var context = TestData.CreateContext();
        var clifton = TestData.BuildProperty("Karachi", "Clifton Penthouse");
        var gulberg = TestData.BuildProperty("Lahore", "Gulberg Office");
        context.Properties.AddRange(clifton, gulberg);
        await context.SaveChangesAsync();

        context.Enquiries.AddRange(
            TestData.BuildEnquiry(clifton.Id, "Buyer One"),
            TestData.BuildEnquiry(gulberg.Id, "Buyer Two"));
        await context.SaveChangesAsync();

        var service = new EnquiryService(context);

        // Act
        var result = await service.GetEnquiriesAsync(
            new EnquiryQueryParameters { Search = "penthouse" });

        // Assert
        Assert.Equal(1, result.TotalCount);
        Assert.Equal("Buyer One", result.Items[0].BuyerName);
    }

    [Fact]
    public async Task GetEnquiriesAsync_Search_NoMatch_ReturnsEmpty()
    {
        // Arrange
        using var context = TestData.CreateContext();
        var property = TestData.BuildProperty("Karachi", "Test Property");
        context.Properties.Add(property);
        await context.SaveChangesAsync();

        context.Enquiries.AddRange(TestData.BuildEnquiries(property.Id, 3));
        await context.SaveChangesAsync();

        var service = new EnquiryService(context);

        // Act
        var result = await service.GetEnquiriesAsync(
            new EnquiryQueryParameters { Search = "xyz-not-found" });

        // Assert
        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
    }

    // ---------- COMBINED FILTERS ----------

    [Fact]
    public async Task GetEnquiriesAsync_StatusPropertyIdAndSearch_AreCombinedWithAnd()
    {
        // Arrange
        using var context = TestData.CreateContext();
        var targetProperty = TestData.BuildProperty("Karachi", "Clifton Villa");
        var otherProperty = TestData.BuildProperty("Lahore", "DHA House");
        context.Properties.AddRange(targetProperty, otherProperty);
        await context.SaveChangesAsync();

        context.Enquiries.AddRange(
            TestData.BuildEnquiry(targetProperty.Id, "Ahmed Khan", EnquiryStatus.pending, buyerEmail: "ahmed.khan@example.com"),
            TestData.BuildEnquiry(targetProperty.Id, "Ahmed Malik", EnquiryStatus.closed, buyerEmail: "ahmed.malik@example.com"),
            TestData.BuildEnquiry(otherProperty.Id, "Ahmed Tariq", EnquiryStatus.pending, buyerEmail: "ahmed.tariq@example.com"),
            TestData.BuildEnquiry(targetProperty.Id, "Bilal Raza", EnquiryStatus.pending, buyerEmail: "bilal.raza@example.com"));
        await context.SaveChangesAsync();

        var service = new EnquiryService(context);

        // Act: targetProperty + pending + "ahmed" => sirf "Ahmed Khan" aana chahiye
        var result = await service.GetEnquiriesAsync(new EnquiryQueryParameters
        {
            PropertyId = targetProperty.Id,
            Status = EnquiryStatus.pending,
            Search = "ahmed"
        });

        // Assert
        Assert.Equal(1, result.TotalCount);
        Assert.Equal("Ahmed Khan", result.Items[0].BuyerName);
    }
}
