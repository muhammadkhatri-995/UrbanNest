using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using UrbanNest.Blazor.Models;

namespace UrbanNest.Blazor.Services;

public class PortalAuthStateProvider : AuthenticationStateProvider
{
    private const string StorageKey = "urbannest_auth_session";

    private static readonly ClaimsPrincipal Anonymous = new(new ClaimsIdentity());

    private readonly ProtectedSessionStorage _sessionStorage;
    private readonly AuthSessionStore _sessionStore;
    private bool _loadedFromStorage;

    public PortalAuthStateProvider(
        ProtectedSessionStorage sessionStorage,
        AuthSessionStore sessionStore)
    {
        _sessionStorage = sessionStorage;
        _sessionStore = sessionStore;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        if (!_loadedFromStorage)
        {
            _loadedFromStorage = true;

            try
            {
                var stored = await _sessionStorage.GetAsync<LoginResponseDto>(StorageKey);
                if (stored.Success && stored.Value is not null && stored.Value.ExpiresAt > DateTime.UtcNow)
                {
                    _sessionStore.SetSession(stored.Value);
                }
                else if (stored.Success)
                {
                    await _sessionStorage.DeleteAsync(StorageKey);
                }
            }
            catch
            {
                // Corrupt ya purani key hone par anonymous treat karo
                _sessionStore.Clear();
            }
        }

        if (!_sessionStore.IsAuthenticated || _sessionStore.User is null)
        {
            return new AuthenticationState(Anonymous);
        }

        return new AuthenticationState(BuildPrincipal(_sessionStore.User));
    }

    public async Task SignInAsync(LoginResponseDto login)
    {
        _sessionStore.SetSession(login);
        _loadedFromStorage = true;
        await _sessionStorage.SetAsync(StorageKey, login);
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(BuildPrincipal(login.User))));
    }

    public async Task SignOutAsync()
    {
        _sessionStore.Clear();
        _loadedFromStorage = true;
        await _sessionStorage.DeleteAsync(StorageKey);
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(Anonymous)));
    }

    private static ClaimsPrincipal BuildPrincipal(UserDto user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role.ToString())
        };

        var identity = new ClaimsIdentity(claims, "JwtAuth");
        return new ClaimsPrincipal(identity);
    }
}
