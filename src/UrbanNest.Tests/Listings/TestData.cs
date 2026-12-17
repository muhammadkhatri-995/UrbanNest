using Microsoft.EntityFrameworkCore;
using UrbanNest.API.Data;
using UrbanNest.API.Features.Listings;


namespace UrbanNest.Tests.Listings;

public static class TestData
{
    // Har call par ek bilkul naya aur khali in-memory database banata hai.
    // Guid.NewGuid() naam ki wajah se har test ka database alag hota hai,
    // is liye ek test ka data doosre test mein nahi jaata.
    public static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    // Ek test property banata hai. Sirf wo cheezein parameter hain jo tests mein badalti hain.
    public static Property BuildProperty(
        string city,
        string title = "Test Property",
        int daysAgo = 0)
    {
        return new Property
        {
            Title = title,
            Description = "Generated test description.",
            City = city,
            Address = "Test Address",
            Price = 10_000_000m,
            Bedrooms = 3,
            Bathrooms = 2,
            AreasqFt = 1500,
            PropertyType = PropertyType.House,
            Status = ListingStatus.Available,
            ImageUrl = null,
            CreatedAt = DateTime.UtcNow.AddDays(-daysAgo)
        };
    }

    // Ek hi city ki 'count' properties banata hai (pagination tests ke liye)
    public static List<Property> BuildProperties(string city, int count)
    {
        var list = new List<Property>();

        for (var i = 1; i <= count; i++)
        {
            // Har property ka CreatedAt alag, taake ordering predictable ho
            list.Add(BuildProperty(city, $"{city} Property {i}", daysAgo: i));
        }

        return list;
    }
}