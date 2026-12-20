using System.ComponentModel.DataAnnotations;

namespace UrbanNest.API.Features.Enquiries;


public class EnquiryQueryParameters
{

    [Range(1, int.MaxValue, ErrorMessage = "Page must be 1 or greater.")]
    public int Page { get; set; } = 1;

    [Range(1, 50, ErrorMessage = "PageSize must be between 1 and 50.")]
    public int PageSize { get; set; } = 10;

    // Optional: Pending, Contacted ya Closed
    public EnquiryStatus? Status { get; set; }

    // Optional: kisi ek property ki enquiries
    [Range(1, int.MaxValue, ErrorMessage = "PropertyId must be 1 or greater.")]
    public int? PropertyId { get; set; }

    // Buyer ka naam, email, phone ya property ka title
    [StringLength(100)]
    public string? Search { get; set; }



}
