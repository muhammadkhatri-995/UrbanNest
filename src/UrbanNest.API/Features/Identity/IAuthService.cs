namespace UrbanNest.API.Features.Identity;

public enum AuthLoginOutcome
{
    Success,
    InvalidCredentials,
    InactiveAccount
}

public interface IAuthService
{
    Task<(AuthLoginOutcome Outcome, LoginResponse? Response)> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default);

    Task<UserDto?> GetCurrentUserAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UserDto>> GetUsersAsync(
        CancellationToken cancellationToken = default);

    Task<(UserDto? User, string? Error)> CreateUserAsync(
        CreateUserRequest request,
        CancellationToken cancellationToken = default);

    Task<(UserDto? User, string? Error, bool NotFound)> UpdateUserStatusAsync(
        int targetUserId,
        bool isActive,
        int actingUserId,
        CancellationToken cancellationToken = default);

    Task<(bool Succeeded, string? Error)> ChangePasswordAsync(
        int userId,
        ChangePasswordRequest request,
        CancellationToken cancellationToken = default);
}
