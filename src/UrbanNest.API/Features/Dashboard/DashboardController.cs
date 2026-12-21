using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrbanNest.API.Features.Identity;

namespace UrbanNest.API.Features.Dashboard;

[ApiController]
[Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Agent)}")]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    // GET /api/dashboard
    [HttpGet]
    [ProducesResponseType(typeof(DashboardSummaryDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<DashboardSummaryDto>> GetSummary(CancellationToken cancellationToken)
    {
        int? restrictToUserId = null;
        if (!User.IsInRole(nameof(UserRole.Admin)))
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(raw, out var id))
            {
                restrictToUserId = id;
            }
        }

        var summary = await _dashboardService.GetSummaryAsync(restrictToUserId, cancellationToken);
        return Ok(summary);
    }
}
