namespace UrbanNest.Blazor.Models;

// UI ke filters ko ek jagah rakhne ke liye
public class ListingFilter
{
    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 9;

    public string? City { get; set; }

    public string? Search { get; set; }

    public PropertyType? PropertyType { get; set; }
}