using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrbanNest.API.Features.Identity;
using UrbanNest.API.Infrastructure;

namespace UrbanNest.API.Features.Enquiries;

[ApiController]
[Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Agent)}")]
[Route("api/[controller]")]
public class EnquiriesController : ControllerBase
{
    private readonly IEnquiryService _enquiryService;

    public EnquiriesController(IEnquiryService enquiryService)
    {
        _enquiryService = enquiryService;
    }

    // POST /api/enquiries (Sirf Agent enquiry submit kar sakta hai)
    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Agent))]
    [ProducesResponseType(typeof(EnquiryDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<EnquiryDto>> CreateEnquiry(
        [FromBody] CreateEnquiryRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var enquiry = await _enquiryService.CreateAsync(request, userId, cancellationToken);

        if (enquiry is null)
        {
            ModelState.AddModelError(
                nameof(request.PropertyId),
                $"Property with id {request.PropertyId} does not exist.");

            return ValidationProblem(ModelState);
        }

        return CreatedAtAction(nameof(GetEnquiry), new { id = enquiry.Id }, enquiry);
    }

    // GET /api/enquiries?page=1&pageSize=10&status=pending&propertyId=5&search=ahmed
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<EnquiryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<EnquiryDto>>> GetEnquiries(
        [FromQuery] EnquiryQueryParameters query,
        CancellationToken cancellationToken)
    {
        var restrictToUserId = GetRestrictedUserId();
        var result = await _enquiryService.GetEnquiriesAsync(query, restrictToUserId, cancellationToken);
        return Ok(result);
    }

    // GET /api/enquiries/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(EnquiryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EnquiryDto>> GetEnquiry(
        int id,
        CancellationToken cancellationToken)
    {
        var restrictToUserId = GetRestrictedUserId();
        var enquiry = await _enquiryService.GetByIdAsync(id, restrictToUserId, cancellationToken);

        if (enquiry is null)
        {
            return EnquiryNotFound(id);
        }

        return Ok(enquiry);
    }

    // PATCH /api/enquiries/5/status   body: { "status": "contracted" }
    // Sirf Admin enquiry ka status update kar sakta hai
    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(EnquiryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<EnquiryDto>> UpdateStatus(
        int id,
        [FromBody] UpdateEnquiryStatusRequest request,
        CancellationToken cancellationToken)
    {
        var enquiry = await _enquiryService.UpdateStatusAsync(id, request.Status!.Value, cancellationToken);

        if (enquiry is null)
        {
            return EnquiryNotFound(id);
        }

        return Ok(enquiry);
    }

    private int? GetCurrentUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(raw, out var id) ? id : null;
    }

    // Admin sab enquiries dekhta hai (null); Agent sirf apni permitted enquiries dekhta hai
    private int? GetRestrictedUserId() =>
        User.IsInRole(nameof(UserRole.Admin)) ? null : GetCurrentUserId();

    private NotFoundObjectResult EnquiryNotFound(int id)
    {
        return NotFound(new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "Enquiry not found",
            Detail = $"No enquiry exists with id {id}."
        });
    }
}
