using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.WebUtilities;
using UrbanNest.Blazor.Models;

namespace UrbanNest.Blazor.Services;

public class EnquiryApiClient
{
    private readonly HttpClient _http;
    private readonly AuthSessionStore _session;

    public EnquiryApiClient(IHttpClientFactory factory, AuthSessionStore session)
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

    // GET api/enquiries?page=..&pageSize=..&status=..&propertyId=..&search=..
    public async Task<PagedResult<EnquiryDto>> GetEnquiriesAsync(
        EnquiryFilter filter,
        CancellationToken cancellationToken = default)
    {
        var query = new Dictionary<string, string?>
        {
            ["page"] = filter.Page.ToString(),
            ["pageSize"] = filter.PageSize.ToString()
        };

        if (filter.Status.HasValue)
        {
            query["status"] = filter.Status.Value.ToString();
        }

        if (filter.PropertyId.HasValue)
        {
            query["propertyId"] = filter.PropertyId.Value.ToString();
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            query["search"] = filter.Search;
        }

        var url = QueryHelpers.AddQueryString("api/enquiries", query);

        AttachToken();
        var result = await _http.GetFromJsonAsync<PagedResult<EnquiryDto>>(
            url, ApiJson.Options, cancellationToken);

        return result ?? new PagedResult<EnquiryDto>();
    }

    // GET api/enquiries/5 (nahi mili to null)
    public async Task<EnquiryDto?> GetEnquiryAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        AttachToken();
        using var response = await _http.GetAsync($"api/enquiries/{id}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<EnquiryDto>(ApiJson.Options, cancellationToken);
    }

    // POST api/enquiries (Sirf Agent role ke liye)
    public async Task<EnquiryDto> CreateEnquiryAsync(
        CreateEnquiryModel request,
        CancellationToken cancellationToken = default)
    {
        AttachToken();
        using var response = await _http.PostAsJsonAsync("api/enquiries", request, ApiJson.Options, cancellationToken);

        if (response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Forbidden)
        {
            var message = await ApiJson.ReadErrorMessageAsync(
                response,
                "Please check the form fields and try again.",
                cancellationToken);
            throw new InvalidOperationException(message);
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<EnquiryDto>(ApiJson.Options, cancellationToken)
            ?? throw new InvalidOperationException("Server returned an empty response.");
    }

    // PATCH api/enquiries/5/status (Sirf Admin role ke liye)
    public async Task<EnquiryDto?> UpdateStatusAsync(
        int id,
        EnquiryStatus status,
        CancellationToken cancellationToken = default)
    {
        using var content = JsonContent.Create(new { status }, options: ApiJson.Options);
        using var message = new HttpRequestMessage(HttpMethod.Patch, $"api/enquiries/{id}/status")
        {
            Content = content
        };

        AttachToken();
        using var response = await _http.SendAsync(message, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        if (response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Forbidden)
        {
            var error = await ApiJson.ReadErrorMessageAsync(
                response,
                "Could not update enquiry status.",
                cancellationToken);
            throw new InvalidOperationException(error);
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<EnquiryDto>(ApiJson.Options, cancellationToken);
    }
}
