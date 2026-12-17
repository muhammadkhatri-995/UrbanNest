using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using UrbanNest.API.Data;
using UrbanNest.API.Features.Listings;
using UrbanNest.API.Infrastructure;

namespace UrbanNest.API.Features.Listings;

public class ListingService : IListingService
{
    private readonly AppDbContext _context;

    // Dependency Injection: .NET khud AppDbContext bana kar yahan de dega
    public ListingService(AppDbContext context)
    {
        _context = context;
    }

    // Property (entity) se PropertyDto banane ka ek hi jagah likha hua rule.
    private static readonly Expression<Func<Property, PropertyDto>> ToDto = p => new PropertyDto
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
    };

    public async Task<PagedResult<PropertyDto>> GetListingsAsync(
        ListingQueryParameters query,
        CancellationToken cancellationToken = default)
    {
        // 1. Query shuru karo. AsNoTracking = sirf parhna hai (tez hota hai).
        IQueryable<Property> properties = _context.Properties.AsNoTracking();

        // 2. City filter (chhote/bade letters ka farq nahi)
        if (!string.IsNullOrWhiteSpace(query.City))
        {
            var city = query.City.Trim().ToLower();
            properties = properties.Where(p => p.City.ToLower() == city);
        }

        // 3. Property type filter
        if (query.PropertyType.HasValue)
        {
            var type = query.PropertyType.Value;
            properties = properties.Where(p => p.PropertyType == type);
        }

        // 4. Search: title, city ya address mein kahin bhi text mil jaye
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLower();
            properties = properties.Where(p =>
                p.Title.ToLower().Contains(term) ||
                p.City.ToLower().Contains(term) ||
                p.Address.ToLower().Contains(term));
        }

        // 5. Filter ke baad kul records kitne hain (pagination metadata ke liye)
        var totalCount = await properties.CountAsync(cancellationToken);

        // 6. Order, Skip, Take, aur DTO mein badlo
        var items = await properties
            .OrderByDescending(p => p.CreatedAt)
            .ThenBy(p => p.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(ToDto)
            .ToListAsync(cancellationToken);

        // 7. Result wrapper bana kar wapas bhejo
        return new PagedResult<PropertyDto>
        {
            Items = items,
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<PropertyDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Properties
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(ToDto)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<string>> GetCitiesAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Properties
            .AsNoTracking()
            .Select(p => p.City)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync(cancellationToken);
    }
}