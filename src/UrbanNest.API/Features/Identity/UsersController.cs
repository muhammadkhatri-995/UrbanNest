using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace UrbanNest.API.Features.Identity;

[ApiController]
[Authorize(Roles = nameof(UserRole.Admin))]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IAuthService _authService;

    public UsersController(IAuthService authService)
    {
        _authService = authService;
    }

    // GET /api/users
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<UserDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<UserDto>>> GetUsers(CancellationToken cancellationToken)
    {
        var users = await _authService.GetUsersAsync(cancellationToken);
        return Ok(users);
    }

    // POST /api/users
    [HttpPost]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UserDto>> CreateUser(
        [FromBody] CreateUserRequest request,
        CancellationToken cancellationToken)
    {
        var (user, error) = await _authService.CreateUserAsync(request, cancellationToken);
        if (error is not null)
        {
            ModelState.AddModelError(nameof(request.Email), error);
            return ValidationProblem(ModelState);
        }

        return CreatedAtAction(nameof(GetUsers), new { id = user!.Id }, user);
    }

    // PATCH /api/users/5/status
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> UpdateStatus(
        int id,
        [FromBody] UpdateUserStatusRequest request,
        CancellationToken cancellationToken)
    {
        var actingUserClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(actingUserClaim, out var actingUserId))
        {
            return Unauthorized();
        }

        var (user, error, notFound) = await _authService.UpdateUserStatusAsync(
            id,
            request.IsActive!.Value,
            actingUserId,
            cancellationToken);

        if (notFound)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "User not found",
                Detail = $"No user exists with id {id}."
            });
        }

        if (error is not null)
        {
            ModelState.AddModelError(nameof(request.IsActive), error);
            return ValidationProblem(ModelState);
        }

        return Ok(user);
    }
}
