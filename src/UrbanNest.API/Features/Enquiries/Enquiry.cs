using UrbanNest.API.Features.Listings;
using Microsoft.EntityFrameworkCore.Metadata.Internal;



namespace UrbanNest.API.Features.Enquiries;

public class Enquiry
{
    public int Id { get; set; }
    public String BuyerName { get; set; }= String.Empty;
    public String BuyerEmail { get; set; } = String.Empty;
    public String BuyerPhone { get; set; } = String.Empty;

    public int PropertyId { get; set; }

    public UrbanNest.API.Features.Listings.Property? Property { get; set; }

    public String Message { get; set; } = String.Empty;

    public EnquiryStatus Status { get; set; } = EnquiryStatus.pending;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

}
