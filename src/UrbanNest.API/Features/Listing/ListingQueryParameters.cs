using System.ComponentModel.DataAnnotations;
using UrbanNest.API.Features.Listings;

namespace UrbanNest.API.Features.Listings;

public class ListingQueryParameters
{
    [Range(1, int.MaxValue, ErrorMessage = "Page must be 1 or greater.")]
    public int Page { get; set; } = 1;

    [Range(1, 50, ErrorMessage = "PageSize must be between 1 and 50.")]
    public int PageSize { get; set; } = 10;

    [StringLength(100)]
    public string? City { get; set; }

    // Title, City ya Address mein text search
    [StringLength(100)]
    public string? Search { get; set; }

    // Optional: House, Apartment, Villa, Plot, Commercial
    public PropertyType? PropertyType { get; set; }
}