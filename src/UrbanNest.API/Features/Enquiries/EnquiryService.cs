using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using UrbanNest.API.Data;
using UrbanNest.API.Infrastructure;

namespace UrbanNest.API.Features.Enquiries;

public class EnquiryService : IEnquiryService
{
    private readonly AppDbContext _context;

    public EnquiryService(AppDbContext context)
    {
        _context = context;
    }

    // Enquiry se EnquiryDto banane ka ek hi jagah likha hua rule.
    // Property ka title aur city EF Core khud join kar ke le aata hai.
    private static readonly Expression<Func<Enquiry, EnquiryDto>> ToDto = e => new EnquiryDto
    {
        Id = e.Id,
        BuyerName = e.BuyerName,
        BuyerEmail = e.BuyerEmail,
        BuyerPhone = e.BuyerPhone,
        PropertyId = e.PropertyId,
        PropertyTitle = e.Property!.Title,
        PropertyCity = e.Property!.City,
        Message = e.Message,
        Status = e.Status,
        CreatedAt = e.CreatedAt
    };

    public async Task<EnquiryDto?> CreateAsync(
        CreateEnquiryRequest request,
        CancellationToken cancellationToken = default)
    {
        // 1. Kya ye property sach mein maujood hai?
        var propertyExists = await _context.Properties
            .AnyAsync(p => p.Id == request.PropertyId, cancellationToken);

        if (!propertyExists)
        {
            return null;
        }

        // 2. Entity banao. Id, Status aur CreatedAt server khud tay karta hai.
        var enquiry = new Enquiry
        {
            PropertyId = request.PropertyId,
            BuyerName = request.BuyerName.Trim(),
            BuyerEmail = request.BuyerEmail.Trim(),
            BuyerPhone = request.BuyerPhone.Trim(),
            Message = request.Message.Trim(),
            Status = EnquiryStatus.pending,
            CreatedAt = DateTime.UtcNow
        };

        // 3. Database mein save karo
        _context.Enquiries.Add(enquiry);
        await _context.SaveChangesAsync(cancellationToken);

        // 4. Property ke title ke saath poora DTO wapas do
        return await GetByIdAsync(enquiry.Id, cancellationToken);
    }

    public async Task<PagedResult<EnquiryDto>> GetEnquiriesAsync(
        EnquiryQueryParameters query,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Enquiry> enquiries = _context.Enquiries.AsNoTracking();

        if (query.Status.HasValue)
        {
            var status = query.Status.Value;
            enquiries = enquiries.Where(e => e.Status == status);
        }

        if (query.PropertyId.HasValue)
        {
            var propertyId = query.PropertyId.Value;
            enquiries = enquiries.Where(e => e.PropertyId == propertyId);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLower();

            enquiries = enquiries.Where(e =>
                e.BuyerName.ToLower().Contains(term) ||
                e.BuyerEmail.ToLower().Contains(term) ||
                e.BuyerPhone.Contains(term) ||
                e.Property!.Title.ToLower().Contains(term));
        }

        var totalCount = await enquiries.CountAsync(cancellationToken);

        // Nayi enquiries pehle. ThenBy(Id) = barabar waqt par bhi order pakka rahe.
        var items = await enquiries
            .OrderByDescending(e => e.CreatedAt)
            .ThenBy(e => e.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(ToDto)
            .ToListAsync(cancellationToken);

        return new PagedResult<EnquiryDto>
        {
            Items = items,
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<EnquiryDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Enquiries
            .AsNoTracking()
            .Where(e => e.Id == id)
            .Select(ToDto)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<EnquiryDto?> UpdateStatusAsync(
        int id,
        EnquiryStatus status,
        CancellationToken cancellationToken = default)
    {
        // Yahan AsNoTracking nahi, kyunke hum ise badalne wale hain (tracking zaroori)
        var enquiry = await _context.Enquiries
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

        if (enquiry is null)
        {
            return null;
        }

        enquiry.Status = status;
        await _context.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }
}