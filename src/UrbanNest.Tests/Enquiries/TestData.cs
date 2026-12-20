using Microsoft.EntityFrameworkCore;
using UrbanNest.API.Data;
using UrbanNest.API.Features.Enquiries;
using UrbanNest.API.Features.Listings;

namespace UrbanNest.Tests.Enquiries;

public static class TestData
{
    // Har call par ek bilkul naya aur khali in-memory database banata hai.
    public static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    // Enquiry ke liye ek parent property banata hai (PropertyId zaroori hota hai).
    public static Property BuildProperty(
        string city = "Karachi",
        string title = "Test Property")
    {
        return new Property
        {
            Title = title,
            Description = "Generated test property description.",
            City = city,
            Address = "Test Address",
            Price = 15_000_000m,
            Bedrooms = 3,
            Bathrooms = 2,
            AreasqFt = 1800,
            PropertyType = PropertyType.House,
            Status = ListingStatus.Available,
            ImageUrl = null,
            CreatedAt = DateTime.UtcNow
        };
    }

    // Ek test enquiry banata hai.
    public static Enquiry BuildEnquiry(
        int propertyId,
        string buyerName = "Ahmed Khan",
        EnquiryStatus status = EnquiryStatus.pending,
        int daysAgo = 0,
        string buyerEmail = "ahmed@example.com",
        string buyerPhone = "+92 300 1234567",
        string message = "I would like to schedule a visit for this property.")
    {
        return new Enquiry
        {
            PropertyId = propertyId,
            BuyerName = buyerName,
            BuyerEmail = buyerEmail,
            BuyerPhone = buyerPhone,
            Message = message,
            Status = status,
            CreatedAt = DateTime.UtcNow.AddDays(-daysAgo)
        };
    }

    // Ek hi property ke liye 'count' enquiries banata hai (pagination tests ke liye).
    public static List<Enquiry> BuildEnquiries(
        int propertyId,
        int count,
        EnquiryStatus status = EnquiryStatus.pending)
    {
        var list = new List<Enquiry>();

        for (var i = 1; i <= count; i++)
        {
            // Har enquiry ka CreatedAt alag, taake ordering predictable ho
            list.Add(BuildEnquiry(
                propertyId,
                buyerName: $"Buyer {i}",
                status: status,
                daysAgo: i,
                buyerEmail: $"buyer{i}@example.com",
                buyerPhone: $"+92 300 00000{i:D2}"));
        }

        return list;
    }

    // CreateAsync tests ke liye request object banata hai.
    public static CreateEnquiryRequest BuildCreateRequest(
        int propertyId,
        string buyerName = "Ahmed Khan",
        string buyerEmail = "ahmed@example.com",
        string buyerPhone = "+92 300 1234567",
        string message = "I am interested in buying this property. Please contact me.")
    {
        return new CreateEnquiryRequest
        {
            PropertyId = propertyId,
            BuyerName = buyerName,
            BuyerEmail = buyerEmail,
            BuyerPhone = buyerPhone,
            Message = message
        };
    }
}
