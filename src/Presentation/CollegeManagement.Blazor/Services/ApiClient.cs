using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CollegeManagement.Blazor.Services;

/// <summary>Raised when an API call returns a non-success status; carries a user-facing message.</summary>
public class ApiException : Exception
{
    public ApiException(string message, HttpStatusCode statusCode) : base(message) => StatusCode = statusCode;
    public HttpStatusCode StatusCode { get; }
}

/// <summary>
/// Thin wrapper over <see cref="HttpClient"/> that (de)serialises with string-enum support
/// and turns problem-details error responses into <see cref="ApiException"/>.
/// </summary>
public class ApiClient
{
    private readonly HttpClient _http;

    public static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public ApiClient(HttpClient http) => _http = http;

    public async Task<T> GetAsync<T>(string url, CancellationToken ct = default)
    {
        var response = await _http.GetAsync(url, ct);
        return await ReadAsync<T>(response, ct);
    }

    public async Task<T> PostAsync<T>(string url, object body, CancellationToken ct = default)
    {
        var response = await _http.PostAsJsonAsync(url, body, JsonOptions, ct);
        return await ReadAsync<T>(response, ct);
    }

    public async Task<T> PutAsync<T>(string url, object body, CancellationToken ct = default)
    {
        var response = await _http.PutAsJsonAsync(url, body, JsonOptions, ct);
        return await ReadAsync<T>(response, ct);
    }

    public async Task DeleteAsync(string url, CancellationToken ct = default)
    {
        var response = await _http.DeleteAsync(url, ct);
        await EnsureSuccessAsync(response, ct);
    }

    private async Task<T> ReadAsync<T>(HttpResponseMessage response, CancellationToken ct)
    {
        await EnsureSuccessAsync(response, ct);
        var data = await response.Content.ReadFromJsonAsync<T>(JsonOptions, ct);
        return data ?? throw new ApiException("Empty response from server.", response.StatusCode);
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken ct)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var message = await ExtractErrorAsync(response, ct);
        throw new ApiException(message, response.StatusCode);
    }

    private static async Task<string> ExtractErrorAsync(HttpResponseMessage response, CancellationToken ct)
    {
        try
        {
            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
            var root = doc.RootElement;

            // Validation problem details: surface the first field error.
            if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
            {
                foreach (var field in errors.EnumerateObject())
                {
                    foreach (var msg in field.Value.EnumerateArray())
                    {
                        return msg.GetString() ?? "Validation failed.";
                    }
                }
            }

            if (root.TryGetProperty("detail", out var detail) && detail.ValueKind == JsonValueKind.String)
            {
                return detail.GetString()!;
            }

            if (root.TryGetProperty("title", out var title) && title.ValueKind == JsonValueKind.String)
            {
                return title.GetString()!;
            }
        }
        catch
        {
            // fall through to a generic message
        }

        return response.StatusCode switch
        {
            HttpStatusCode.Unauthorized => "You are not signed in.",
            HttpStatusCode.Forbidden => "You do not have permission to perform this action.",
            _ => $"Request failed ({(int)response.StatusCode})."
        };
    }
}
