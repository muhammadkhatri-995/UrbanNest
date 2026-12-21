using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace UrbanNest.Blazor.Services;

internal static class ApiJson
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private sealed class ApiProblemPayload
    {
        public string? Title { get; set; }
        public string? Detail { get; set; }
        public Dictionary<string, string[]>? Errors { get; set; }
    }

    public static async Task<string> ReadErrorMessageAsync(
        HttpResponseMessage response,
        string fallbackMessage,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var payload = await response.Content.ReadFromJsonAsync<ApiProblemPayload>(Options, cancellationToken);
            if (payload?.Errors is { Count: > 0 })
            {
                var first = payload.Errors.Values.SelectMany(v => v).FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(first))
                {
                    return first;
                }
            }

            if (!string.IsNullOrWhiteSpace(payload?.Detail))
            {
                return payload.Detail;
            }

            if (!string.IsNullOrWhiteSpace(payload?.Title))
            {
                return payload.Title;
            }
        }
        catch
        {
            // Ignore malformed error body and fall back
        }

        return fallbackMessage;
    }
}
