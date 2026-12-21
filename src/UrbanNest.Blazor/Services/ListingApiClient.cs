using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.WebUtilities;
using UrbanNest.Blazor.Models;

namespace UrbanNest.Blazor.Services;

public class ListingApiClient
{
    // API enums ko text ("Available") mein bhejti hai, is liye converter zaroori hai
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _http;
    private readonly AuthSessionStore _session;

    public ListingApiClient(IHttpClientFactory factory, AuthSessionStore session)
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

    // GET api/listings?page=..&pageSize=..&city=..&search=..&propertyType=..
    public async Task<PagedResult<PropertyDto>> GetListingsAsync(
        ListingFilter filter,
        CancellationToken cancellationToken = default)
    {
        var query = new Dictionary<string, string?>
        {
            ["page"] = filter.Page.ToString(),
            ["pageSize"] = filter.PageSize.ToString()
        };

        // Sirf wohi filters bhejo jo user ne chune hain
        if (!string.IsNullOrWhiteSpace(filter.City))
        {
            query["city"] = filter.City;
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            query["search"] = filter.Search;
        }

        if (filter.PropertyType.HasValue)
        {
            query["propertyType"] = filter.PropertyType.Value.ToString();
        }

        var url = QueryHelpers.AddQueryString("api/listings", query);

        AttachToken();
        var result = await _http.GetFromJsonAsync<PagedResult<PropertyDto>>(
            url, JsonOptions, cancellationToken);

        return result ?? new PagedResult<PropertyDto>();
    }

    // GET api/listings/5 (nahi mili to null)
    public async Task<PropertyDto?> GetListingAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        AttachToken();
        using var response = await _http.GetAsync($"api/listings/{id}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<PropertyDto>(JsonOptions, cancellationToken);
    }

    // GET api/listings/cities
    public async Task<IReadOnlyList<string>> GetCitiesAsync(
        CancellationToken cancellationToken = default)
    {
        AttachToken();
        var cities = await _http.GetFromJsonAsync<List<string>>(
            "api/listings/cities", JsonOptions, cancellationToken);

        return cities ?? new List<string>();
    }
}