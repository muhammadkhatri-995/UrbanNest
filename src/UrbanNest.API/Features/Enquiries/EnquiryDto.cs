namespace UrbanNest.API.Features.Enquiries;

public class EnquiryDto
{
    public int Id { get; set; }

    public string BuyerName { get; set; } = string.Empty;

    public string BuyerEmail { get; set; } = string.Empty;

    public string BuyerPhone { get; set; } = string.Empty;

    public int PropertyId { get; set; }

    public int? CreatedByUserId { get; set; }

    public string? CreatedByUserName { get; set; }

    public string Message { get; set; } = string.Empty;

    public String PropertyTitle { get; set; } = string.Empty;

    public string PropertyCity { get; set; } = string.Empty;

    public EnquiryStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }
}
