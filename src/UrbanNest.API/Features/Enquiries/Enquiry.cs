using UrbanNest.API.Features.Identity;
using UrbanNest.API.Features.Listings;

namespace UrbanNest.API.Features.Enquiries;

public class Enquiry
{
    public int Id { get; set; }

    public string BuyerName { get; set; } = string.Empty;

    public string BuyerEmail { get; set; } = string.Empty;

    public string BuyerPhone { get; set; } = string.Empty;

    public int PropertyId { get; set; }

    public Property? Property { get; set; }

    // Kis agent ne ye enquiry record ki (null agar external/public source se aaye)
    public int? CreatedByUserId { get; set; }

    public User? CreatedByUser { get; set; }

    public string Message { get; set; } = string.Empty;

    public EnquiryStatus Status { get; set; } = EnquiryStatus.pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
