using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using UrbanNest.Blazor.Models;

namespace UrbanNest.Blazor.Services;

public class UsersApiClient
{
    private readonly HttpClient _http;
    private readonly AuthSessionStore _session;

    public UsersApiClient(IHttpClientFactory factory, AuthSessionStore session)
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

    public async Task<IReadOnlyList<UserDto>> GetUsersAsync(CancellationToken cancellationToken = default)
    {
        AttachToken();
        var users = await _http.GetFromJsonAsync<List<UserDto>>(
            "api/users",
            ApiJson.Options,
            cancellationToken);

        return users ?? new List<UserDto>();
    }

    public async Task<UserDto> CreateUserAsync(
        CreateUserModel model,
        CancellationToken cancellationToken = default)
    {
        AttachToken();
        using var response = await _http.PostAsJsonAsync("api/users", model, ApiJson.Options, cancellationToken);

        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            var message = await ApiJson.ReadErrorMessageAsync(
                response,
                "Please check user details and try again.",
                cancellationToken);
            throw new InvalidOperationException(message);
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<UserDto>(ApiJson.Options, cancellationToken)
            ?? throw new InvalidOperationException("Server returned an empty response.");
    }

    public async Task<UserDto?> UpdateUserStatusAsync(
        int id,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        using var content = JsonContent.Create(new { isActive }, options: ApiJson.Options);
        using var message = new HttpRequestMessage(HttpMethod.Patch, $"api/users/{id}/status")
        {
            Content = content
        };

        AttachToken();
        using var response = await _http.SendAsync(message, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            var error = await ApiJson.ReadErrorMessageAsync(
                response,
                "Could not update user status.",
                cancellationToken);
            throw new InvalidOperationException(error);
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<UserDto>(ApiJson.Options, cancellationToken);
    }
}
