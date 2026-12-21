using System.Net.Http.Headers;
using System.Net.Http.Json;
using UrbanNest.Blazor.Models;

namespace UrbanNest.Blazor.Services;

public class DashboardApiClient
{
    private readonly HttpClient _http;
    private readonly AuthSessionStore _session;

    public DashboardApiClient(IHttpClientFactory factory, AuthSessionStore session)
    {
        _http = factory.CreateClient("UrbanNestApi");
        _session = session;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        _http.DefaultRequestHeaders.Authorization = _session.IsAuthenticated && !string.IsNullOrWhiteSpace(_session.Token)
            ? new AuthenticationHeaderValue("Bearer", _session.Token)
            : null;

        var summary = await _http.GetFromJsonAsync<DashboardSummaryDto>(
            "api/dashboard",
            ApiJson.Options,
            cancellationToken);

        return summary ?? new DashboardSummaryDto();
    }
}
