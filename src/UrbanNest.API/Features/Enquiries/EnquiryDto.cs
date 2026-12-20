
using System.Reflection.Metadata;

namespace UrbanNest.API.Features.Enquiries; 

public class EnquiryDto
{
     public int Id { get; set; }
    public String BuyerName { get; set; } = String.Empty;
    public String BuyerEmail { get; set; } = String.Empty;
    public String BuyerPhone { get; set; } = String.Empty;
    public int PropertyId { get; set; }
    public String Message { get; set; } = String.Empty;
    
    public String PropertyTitle { get; set; } = String.Empty;
    public String PropertyCity { get; set; } = String.Empty;
    public EnquiryStatus Status { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;


}
