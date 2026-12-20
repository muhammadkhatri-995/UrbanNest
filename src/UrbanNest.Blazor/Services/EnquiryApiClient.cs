using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.WebUtilities;
using UrbanNest.Blazor.Models;

namespace UrbanNest.Blazor.Services;

public class EnquiryApiClient
{
    // API enums ko text ("pending") mein bhejti hai, is liye converter zaroori hai
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _http;

    public EnquiryApiClient(HttpClient http)
    {
        _http = http;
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

        var result = await _http.GetFromJsonAsync<PagedResult<EnquiryDto>>(
            url, JsonOptions, cancellationToken);

        return result ?? new PagedResult<EnquiryDto>();
    }

    // GET api/enquiries/5 (nahi mili to null)
    public async Task<EnquiryDto?> GetEnquiryAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        using var response = await _http.GetAsync($"api/enquiries/{id}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<EnquiryDto>(JsonOptions, cancellationToken);
    }

    // PATCH api/enquiries/5/status
    public async Task<EnquiryDto?> UpdateStatusAsync(
        int id,
        EnquiryStatus status,
        CancellationToken cancellationToken = default)
    {
        using var content = JsonContent.Create(new { status }, options: JsonOptions);
        using var message = new HttpRequestMessage(HttpMethod.Patch, $"api/enquiries/{id}/status")
        {
            Content = content
        };

        using var response = await _http.SendAsync(message, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<EnquiryDto>(JsonOptions, cancellationToken);
    }
}
