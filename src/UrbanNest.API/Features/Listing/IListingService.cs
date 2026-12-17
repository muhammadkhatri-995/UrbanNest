using UrbanNest.API.Features.Listings;
using UrbanNest.API.Infrastructure;

namespace UrbanNest.API.Features.Listings;

public interface IListingService
{
    Task<PagedResult<PropertyDto>> GetListingsAsync(
        ListingQueryParameters query,
        CancellationToken cancellationToken = default);

    Task<PropertyDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    // Database mein maujood unique cities (A-Z order mein)
    Task<IReadOnlyList<string>> GetCitiesAsync(
        CancellationToken cancellationToken = default);
}