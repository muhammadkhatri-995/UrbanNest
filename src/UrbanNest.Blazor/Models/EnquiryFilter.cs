namespace UrbanNest.Blazor.Models;

// UI ke filters ko ek jagah rakhne ke liye
public class EnquiryFilter
{
    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 9;

    public EnquiryStatus? Status { get; set; }

    public int? PropertyId { get; set; }

    public string? Search { get; set; }
}
