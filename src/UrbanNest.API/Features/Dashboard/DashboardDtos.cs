using UrbanNest.API.Features.Enquiries;
using UrbanNest.API.Features.Listings;

namespace UrbanNest.API.Features.Dashboard;

public class PropertyTypeCountDto
{
    public PropertyType PropertyType { get; set; }

    public int Count { get; set; }
}

public class PropertyStatusCountDto
{
    public ListingStatus Status { get; set; }

    public int Count { get; set; }
}

public class DashboardSummaryDto
{
    public int TotalProperties { get; set; }

    public int ActiveListings { get; set; }

    public int TotalEnquiries { get; set; }

    public int PendingEnquiries { get; set; }

    public List<PropertyTypeCountDto> PropertiesByType { get; set; } = new();

    public List<PropertyStatusCountDto> PropertiesByStatus { get; set; } = new();

    public List<PropertyDto> RecentProperties { get; set; } = new();

    public List<EnquiryDto> RecentEnquiries { get; set; } = new();
}
