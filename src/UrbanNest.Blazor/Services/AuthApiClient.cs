using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using UrbanNest.Blazor.Models;

namespace UrbanNest.Blazor.Services;

public class AuthApiClient
{
    private readonly HttpClient _http;
    private readonly AuthSessionStore _session;

    public AuthApiClient(IHttpClientFactory factory, AuthSessionStore session)
    {
        _http = factory.CreateClient("UrbanNestApi");
        _session = session;
    }

    private void AttachToken()
    {
        _http.DefaultRequestHeaders.Authorization = _session.IsAuthenticated && !string.IsNullOrWhiteSpace(_session.Token)
            ? new AuthenticationHeaderValue("Bearer", _session.Token)
            : null;
    }

    public async Task<LoginResponseDto> LoginAsync(
        LoginModel model,
        CancellationToken cancellationToken = default)
    {
        using var response = await _http.PostAsJsonAsync("api/auth/login", model, ApiJson.Options, cancellationToken);

        if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden or HttpStatusCode.BadRequest)
        {
            var message = await ApiJson.ReadErrorMessageAsync(
                response,
                "Invalid email or password.",
                cancellationToken);
            throw new InvalidOperationException(message);
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<LoginResponseDto>(ApiJson.Options, cancellationToken)
            ?? throw new InvalidOperationException("Server returned an empty login response.");
    }

    public async Task<UserDto?> GetCurrentUserAsync(CancellationToken cancellationToken = default)
    {
        AttachToken();
        using var response = await _http.GetAsync("api/auth/me", cancellationToken);
        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<UserDto>(ApiJson.Options, cancellationToken);
    }

    public async Task ChangePasswordAsync(
        ChangePasswordModel model,
        CancellationToken cancellationToken = default)
    {
        AttachToken();
        using var response = await _http.PostAsJsonAsync("api/auth/change-password", model, ApiJson.Options, cancellationToken);

        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            var message = await ApiJson.ReadErrorMessageAsync(
                response,
                "Could not update password.",
                cancellationToken);
            throw new InvalidOperationException(message);
        }

        response.EnsureSuccessStatusCode();
    }
}
