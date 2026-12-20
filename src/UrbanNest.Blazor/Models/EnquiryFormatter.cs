namespace UrbanNest.Blazor.Models;

// Display ke liye chhote helpers: status label aur time formatting
public static class EnquiryFormatter
{
    public static string StatusLabel(EnquiryStatus status) => status switch
    {
        EnquiryStatus.pending => "Pending",
        EnquiryStatus.contracted => "Contacted",
        EnquiryStatus.closed => "Closed",
        _ => status.ToString()
    };
}
