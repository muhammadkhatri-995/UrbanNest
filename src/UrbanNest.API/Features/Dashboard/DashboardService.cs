using Microsoft.EntityFrameworkCore;
using UrbanNest.API.Data;
using UrbanNest.API.Features.Enquiries;
using UrbanNest.API.Features.Listings;

namespace UrbanNest.API.Features.Dashboard;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _context;

    public DashboardService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync(
        int? restrictToUserId = null,
        CancellationToken cancellationToken = default)
    {
        var propertiesQuery = _context.Properties.AsNoTracking();

        var totalProperties = await propertiesQuery.CountAsync(cancellationToken);
        var activeListings = await propertiesQuery
            .CountAsync(p => p.Status == ListingStatus.Available, cancellationToken);

        var propertiesByType = await propertiesQuery
            .GroupBy(p => p.PropertyType)
            .Select(g => new PropertyTypeCountDto
            {
                PropertyType = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(x => x.Count)
            .ToListAsync(cancellationToken);

        var propertiesByStatus = await propertiesQuery
            .GroupBy(p => p.Status)
            .Select(g => new PropertyStatusCountDto
            {
                Status = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(x => x.Count)
            .ToListAsync(cancellationToken);

        var recentProperties = await propertiesQuery
            .OrderByDescending(p => p.CreatedAt)
            .ThenBy(p => p.Id)
            .Take(5)
            .Select(p => new PropertyDto
            {
                Id = p.Id,
                Title = p.Title,
                Description = p.Description,
                City = p.City,
                Address = p.Address,
                Price = p.Price,
                Bedrooms = p.Bedrooms,
                Bathrooms = p.Bathrooms,
                AreaSqFt = p.AreasqFt,
                PropertyType = p.PropertyType,
                Status = p.Status,
                ImageUrl = p.ImageUrl,
                CreatedAt = p.CreatedAt
            })
            .ToListAsync(cancellationToken);

        var enquiriesQuery = _context.Enquiries.AsNoTracking();
        if (restrictToUserId.HasValue)
        {
            var userId = restrictToUserId.Value;
            enquiriesQuery = enquiriesQuery.Where(e => e.CreatedByUserId == userId);
        }

        var totalEnquiries = await enquiriesQuery.CountAsync(cancellationToken);
        var pendingEnquiries = await enquiriesQuery
            .CountAsync(e => e.Status == EnquiryStatus.pending, cancellationToken);

        var recentEnquiries = await enquiriesQuery
            .OrderByDescending(e => e.CreatedAt)
            .ThenBy(e => e.Id)
            .Take(5)
            .Select(e => new EnquiryDto
            {
                Id = e.Id,
                BuyerName = e.BuyerName,
                BuyerEmail = e.BuyerEmail,
                BuyerPhone = e.BuyerPhone,
                PropertyId = e.PropertyId,
                CreatedByUserId = e.CreatedByUserId,
                CreatedByUserName = e.CreatedByUser != null ? e.CreatedByUser.FullName : null,
                PropertyTitle = e.Property!.Title,
                PropertyCity = e.Property!.City,
                Message = e.Message,
                Status = e.Status,
                CreatedAt = e.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return new DashboardSummaryDto
        {
            TotalProperties = totalProperties,
            ActiveListings = activeListings,
            TotalEnquiries = totalEnquiries,
            PendingEnquiries = pendingEnquiries,
            PropertiesByType = propertiesByType,
            PropertiesByStatus = propertiesByStatus,
            RecentProperties = recentProperties,
            RecentEnquiries = recentEnquiries
        };
    }
}
