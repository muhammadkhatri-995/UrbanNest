using Microsoft.AspNetCore.Mvc;
using UrbanNest.API.Infrastructure;

namespace UrbanNest.API.Features.Enquiries;

[ApiController]
[Route("api/[controller]")]
public class EnquiriesController : ControllerBase
{
    private readonly IEnquiryService _enquiryService;

    public EnquiriesController(IEnquiryService enquiryService)
    {
        _enquiryService = enquiryService;
    }

    // POST /api/enquiries
    [HttpPost]
    [ProducesResponseType(typeof(EnquiryDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EnquiryDto>> CreateEnquiry(
        [FromBody] CreateEnquiryRequest request,
        CancellationToken cancellationToken)
    {
        var enquiry = await _enquiryService.CreateAsync(request, cancellationToken);

        if (enquiry is null)
        {
            // Property maujood nahi: PropertyId field par error laga kar 400 bhejo
            ModelState.AddModelError(
                nameof(request.PropertyId),
                $"Property with id {request.PropertyId} does not exist.");

            return ValidationProblem(ModelState);
        }

        // 201 Created + Location header (nayi enquiry ka URL)
        return CreatedAtAction(nameof(GetEnquiry), new { id = enquiry.Id }, enquiry);
    }

    // GET /api/enquiries?page=1&pageSize=10&status=Pending&propertyId=5&search=ahmed
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<EnquiryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<EnquiryDto>>> GetEnquiries(
        [FromQuery] EnquiryQueryParameters query,
        CancellationToken cancellationToken)
    {
        var result = await _enquiryService.GetEnquiriesAsync(query, cancellationToken);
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
        var enquiry = await _enquiryService.GetByIdAsync(id, cancellationToken);

        if (enquiry is null)
        {
            return EnquiryNotFound(id);
        }

        return Ok(enquiry);
    }

    // PATCH /api/enquiries/5/status   body: { "status": "Contacted" }
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(EnquiryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EnquiryDto>> UpdateStatus(
        int id,
        [FromBody] UpdateEnquiryStatusRequest request,
        CancellationToken cancellationToken)
    {
        // [Required] pehle hi check kar chuka hai, is liye Value yahan safe hai
        var enquiry = await _enquiryService.UpdateStatusAsync(id, request.Status!.Value, cancellationToken);

        if (enquiry is null)
        {
            return EnquiryNotFound(id);
        }

        return Ok(enquiry);
    }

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