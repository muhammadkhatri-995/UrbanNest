using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrbanNest.API.Features.Listings;
using UrbanNest.API.Infrastructure;

namespace UrbanNest.API.Features.Listings;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ListingsController : ControllerBase
{
    private readonly IListingService _listingService;

    public ListingsController(IListingService listingService)
    {
        _listingService = listingService;
    }

    // GET /api/listings?page=1&pageSize=10&city=Karachi&search=clifton&propertyType=Apartment
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<PropertyDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<PropertyDto>>> GetListings(
        [FromQuery] ListingQueryParameters query,
        CancellationToken cancellationToken)
    {
        var result = await _listingService.GetListingsAsync(query, cancellationToken);
        return Ok(result);
    }

    // GET /api/listings/cities
    [HttpGet("cities")]
    [ProducesResponseType(typeof(IReadOnlyList<string>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<string>>> GetCities(
        CancellationToken cancellationToken)
    {
        var cities = await _listingService.GetCitiesAsync(cancellationToken);
        return Ok(cities);
    }

    // GET /api/listings/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(PropertyDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PropertyDto>> GetListing(
        int id,
        CancellationToken cancellationToken)
    {
        var property = await _listingService.GetByIdAsync(id, cancellationToken);

        if (property is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Property not found",
                Detail = $"No property exists with id {id}."
            });
        }

        return Ok(property);
    }
}