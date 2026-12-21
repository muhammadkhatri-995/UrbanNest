using UrbanNest.API.Infrastructure;

namespace UrbanNest.API.Features.Enquiries;

public interface IEnquiryService
{
    Task<EnquiryDto?> CreateAsync(
        CreateEnquiryRequest request,
        int? createdByUserId = null,
        CancellationToken cancellationToken = default);

    Task<PagedResult<EnquiryDto>> GetEnquiriesAsync(
        EnquiryQueryParameters parameters,
        int? restrictToUserId = null,
        CancellationToken cancellationToken = default);

    Task<EnquiryDto?> GetByIdAsync(
        int id,
        int? restrictToUserId = null,
        CancellationToken cancellationToken = default);

    Task<EnquiryDto?> UpdateStatusAsync(
        int id,
        EnquiryStatus status,
        CancellationToken cancellationToken = default);
}
